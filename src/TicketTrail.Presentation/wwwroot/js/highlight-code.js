document.addEventListener('DOMContentLoaded', function() {
    // Enhanced regex patterns for better language detection
    const patterns = {
        json: {
            regex: /^\s*[\{\[][\s\S]*[\}\]]\s*$/,
            verify: function(code) {
                try {
                    JSON.parse(code);
                    return true;
                } catch (e) {
                    return false;
                }
            },
            mode: 'application/json'
        },
        html: {
            regex: /^\s*<!DOCTYPE html>|<html|<body|<head|<div|<span|<p|<script|<link|<meta|<table|<form/i,
            mode: 'htmlmixed'
        },
        xml: {
            regex: /^\s*<\?xml|<[a-zA-Z][a-zA-Z0-9]*(\s+[a-zA-Z][a-zA-Z0-9]*:[a-zA-Z][a-zA-Z0-9]*=|\s+xmlns:|\s+xmlns=)|<[a-zA-Z][a-zA-Z0-9]*\s*>\s*<\//i,
            mode: 'xml'
        },
        yaml: {
            regex: /^\s*(([\w\-]+):\s+([\w\-]+)($|\s)|[\w\-]+:\s*$|[\w\-]+:\s+[>|])/m,
            mode: 'yaml'
        },
        dockerfile: {
            regex: /^\s*(FROM|MAINTAINER|RUN|CMD|LABEL|EXPOSE|ENV|ADD|COPY|ENTRYPOINT|VOLUME|USER|WORKDIR|ARG|ONBUILD|STOPSIGNAL|HEALTHCHECK|SHELL)\s+/im,
            mode: 'dockerfile'
        },
        bash: {
            regex: /^\s*(#!\/bin\/(ba)?sh|function\s+\w+\s*\(\)|export\s+\w+|source\s+|alias\s+|if\s+\[\[|for\s+\w+\s+in)/m,
            mode: 'shell'
        },
        powershell: {
            regex: /^\s*(#|<#|function\s+\w+-\w+|param\(|Get-|Set-|Write-|New-|ForEach-Object|Where-Object)/m,
            mode: 'powershell'
        },
        logs: {
            regex: /^\s*(\d{4}-\d{2}-\d{2}|\[\d{1,2}\/\w{3}\/\d{4}|\d{1,2}:\d{2}:\d{2}|\w{3}\s+\d{1,2}\s+\d{1,2}:\d{2}:\d{2}|\d{1,2}\/\d{1,2}\/\d{2,4}\s+\d{1,2}:\d{2}:\d{2})/m,
            mode: 'shell'
        },
        sql: {
            regex: /^\s*(SELECT|INSERT|UPDATE|DELETE|CREATE|ALTER|DROP|TRUNCATE|GRANT|REVOKE|COMMIT|ROLLBACK|WITH|EXEC|EXECUTE|CALL|MERGE)\s+/im,
            mode: 'text/x-sql'
        },
        javascript: {
            regex: /^\s*(const|let|var|function|import|export|class|async|await|=>|console\.log|document\.)/m,
            mode: 'javascript'
        },
        python: {
            regex: /^\s*(import\s+\w+|from\s+\w+\s+import|def\s+\w+\s*\(|class\s+\w+(\s*\([\w.]+\))?\s*:|@\w+|if\s+__name__\s*==\s*('|")__main__\1:)/m,
            mode: 'python'
        },
        java: {
            regex: /^\s*(package\s+[\w.]+;|import\s+[\w.]+;|public\s+(class|interface|enum)|@Override|class\s+\w+\s+(extends|implements))/m,
            mode: 'text/x-java'
        },
        csharp: {
            regex: /^\s*(using\s+[\w.]+;|namespace\s+[\w.]+|public\s+(class|interface|enum|struct|record)|private\s+|protected\s+|internal\s+)/m,
            mode: 'text/x-csharp'
        },
        go: {
            regex: /^\s*(package\s+\w+|import\s+\(|import\s+"|func\s+\w+|type\s+\w+\s+struct|go\s+func)/m,
            mode: 'go'
        },
        nginx: {
            regex: /^\s*(server|location|http|events|worker_processes|upstream|proxy_pass|listen|root|index|server_name)/m,
            mode: 'nginx'
        },
        markdown: {
            regex: /^\s*(#{1,6}\s+|\*\s+|\d+\.\s+|\*\*|__|\[.*\]\(.*\)|```)/m,
            mode: 'markdown'
        },
        css: {
            regex: /^\s*(@media|@import|@keyframes|\.|#|\*|body|html|div|span|a|p|h[1-6])\s*\{/m,
            mode: 'css'
        },
        properties: {
            regex: /^\s*([\w.-]+)\s*=\s*(.*?)$/m,
            mode: 'properties'
        }
    };

    // Create backup mode selector for both editors
    function createModeSelector(editorId, infoBarId) {
        const container = document.createElement('div');
        container.className = 'backup-mode-select';
        container.innerHTML = `
                <select id="${editorId}-mode-selector">
                    <option value="text">Plain Text</option>
                    <option value="javascript">JavaScript/JSON</option>
                    <option value="htmlmixed">HTML</option>
                    <option value="xml">XML</option>
                    <option value="yaml">YAML</option>
                    <option value="shell">Shell/Logs</option>
                    <option value="python">Python</option>
                    <option value="text/x-java">Java</option>
                    <option value="text/x-csharp">C#</option>
                    <option value="go">Go</option>
                    <option value="nginx">Nginx Config</option>
                    <option value="powershell">PowerShell</option>
                    <option value="dockerfile">Dockerfile</option>
                    <option value="text/x-sql">SQL</option>
                    <option value="properties">Properties/Config</option>
                    <option value="css">CSS</option>
                    <option value="markdown">Markdown</option>
                </select>
            `;
        document.getElementById(infoBarId).appendChild(container);
        return document.getElementById(`${editorId}-mode-selector`);
    }

    // Enhanced language detection function
    function detectLanguage(code) {
        if (!code || code.trim() === '') return 'text';

        // Try to detect based on regex patterns
        for (const [lang, config] of Object.entries(patterns)) {
            if (config.regex.test(code)) {
                // For JSON, verify it's valid
                if (lang === 'json' && config.verify) {
                    if (config.verify(code)) {
                        return config.mode;
                    }
                    continue;
                }
                return config.mode;
            }
        }

        return 'text'; // Default to plain text
    }

    // Function to get human-readable name for mode
    function getModeDisplayName(mode) {
        const modeNames = {
            'javascript': 'JavaScript',
            'application/json': 'JSON',
            'text/x-java': 'Java',
            'text/x-csharp': 'C#',
            'text/x-sql': 'SQL',
            'htmlmixed': 'HTML',
            'xml': 'XML',
            'yaml': 'YAML',
            'shell': 'Shell/Logs',
            'powershell': 'PowerShell',
            'python': 'Python',
            'go': 'Go',
            'nginx': 'Nginx',
            'dockerfile': 'Dockerfile',
            'markdown': 'Markdown',
            'css': 'CSS',
            'properties': 'Properties',
            'text': 'Plain Text'
        };
        return modeNames[mode] || mode;
    }

    // Create Data editor with toolbar
    const dataEditorContainer = document.getElementById('code-editor');

    // Add toolbar with manual mode override
    const dataToolbar = document.createElement('div');
    dataToolbar.className = 'editor-toolbar';
    dataToolbar.innerHTML = `<span>Override language:</span>`;
    dataEditorContainer.appendChild(dataToolbar);

    // Create editor div
    const dataEditorDiv = document.createElement('div');
    dataEditorContainer.appendChild(dataEditorDiv);

    // Add info bar
    const dataInfoBar = document.createElement('div');
    dataInfoBar.id = 'data-info-bar';
    dataInfoBar.className = 'editor-info-bar';
    dataInfoBar.innerHTML = '<span>Auto-detected: <span id="data-language-info">Plain Text</span></span>';
    dataEditorContainer.appendChild(dataInfoBar);

    // Create mode selector
    const dataModeSelector = createModeSelector('data', 'data-info-bar');

    // Initialize CodeMirror for Data field
    const dataEditor = CodeMirror(dataEditorDiv, {
        mode: 'text',
        theme: 'monokai',
        lineNumbers: true,
        lineWrapping: true,
        matchBrackets: true,
        autoCloseBrackets: true,
        styleActiveLine: true,
        indentUnit: 2,
        tabSize: 2,
        extraKeys: {
            "Tab": function(cm) {
                if (cm.somethingSelected()) {
                    cm.indentSelection("add");
                } else {
                    cm.replaceSelection("  ", "end");
                }
            }
        }
    });

    // Set initial value from hidden field if exists
    const dataInput = document.getElementById('Data');
    if (dataInput.value) {
        dataEditor.setValue(dataInput.value);
        // Auto-detect and set mode with delay to ensure content is properly processed
        setTimeout(() => {
            const detectedMode = detectLanguage(dataInput.value);
            dataEditor.setOption('mode', detectedMode);
            dataModeSelector.value = detectedMode;
            document.getElementById('data-language-info').textContent = getModeDisplayName(detectedMode);
        }, 50);
    }

    // Set up delayed detection to avoid detecting on every keystroke
    let dataDetectionTimeout;
    dataEditor.on('change', function() {
        clearTimeout(dataDetectionTimeout);
        dataDetectionTimeout = setTimeout(() => {
            const content = dataEditor.getValue();
            if (content.length > 10) { // Only try to detect if there's enough content
                const detectedMode = detectLanguage(content);
                dataEditor.setOption('mode', detectedMode);
                dataModeSelector.value = detectedMode;
                document.getElementById('data-language-info').textContent = getModeDisplayName(detectedMode);
            }
        }, 500);
    });

    // Manual mode selection
    dataModeSelector.addEventListener('change', function() {
        dataEditor.setOption('mode', this.value);
        document.getElementById('data-language-info').textContent = getModeDisplayName(this.value);
    });

    // Create Root Cause editor with toolbar
    const rootCauseContainer = document.getElementById('root-cause-editor');

    // Add toolbar with manual mode override
    const rootCauseToolbar = document.createElement('div');
    rootCauseToolbar.className = 'editor-toolbar';
    rootCauseToolbar.innerHTML = `<span>Override language:</span>`;
    rootCauseContainer.appendChild(rootCauseToolbar);

    // Create editor div
    const rootCauseEditorDiv = document.createElement('div');
    rootCauseContainer.appendChild(rootCauseEditorDiv);

    // Add info bar
    const rootCauseInfoBar = document.createElement('div');
    rootCauseInfoBar.id = 'root-cause-info-bar';
    rootCauseInfoBar.className = 'editor-info-bar';
    rootCauseInfoBar.innerHTML = '<span>Auto-detected: <span id="root-cause-language-info">Plain Text</span></span>';
    rootCauseContainer.appendChild(rootCauseInfoBar);

    // Create mode selector
    const rootCauseModeSelector = createModeSelector('root-cause', 'root-cause-info-bar');

    // Initialize CodeMirror for Root Cause field
    const rootCauseEditor = CodeMirror(rootCauseEditorDiv, {
        mode: 'text',
        theme: 'monokai',
        lineNumbers: true,
        lineWrapping: true,
        matchBrackets: true,
        autoCloseBrackets: true,
        styleActiveLine: true,
        indentUnit: 2,
        tabSize: 2,
        extraKeys: {
            "Tab": function(cm) {
                if (cm.somethingSelected()) {
                    cm.indentSelection("add");
                } else {
                    cm.replaceSelection("  ", "end");
                }
            }
        }
    });

    // Set initial value from hidden field if exists
    const rootCauseInput = document.getElementById('RootCause');
    if (rootCauseInput.value) {
        rootCauseEditor.setValue(rootCauseInput.value);
        // Auto-detect and set mode with delay
        setTimeout(() => {
            const detectedMode = detectLanguage(rootCauseInput.value);
            rootCauseEditor.setOption('mode', detectedMode);
            rootCauseModeSelector.value = detectedMode;
            document.getElementById('root-cause-language-info').textContent = getModeDisplayName(detectedMode);
        }, 50);
    }

    // Set up delayed detection to avoid detecting on every keystroke
    let rootCauseDetectionTimeout;
    rootCauseEditor.on('change', function() {
        clearTimeout(rootCauseDetectionTimeout);
        rootCauseDetectionTimeout = setTimeout(() => {
            const content = rootCauseEditor.getValue();
            if (content.length > 10) { // Only try to detect if there's enough content
                const detectedMode = detectLanguage(content);
                rootCauseEditor.setOption('mode', detectedMode);
                rootCauseModeSelector.value = detectedMode;
                document.getElementById('root-cause-language-info').textContent = getModeDisplayName(detectedMode);
            }
        }, 500);
    });

    // Manual mode selection
    rootCauseModeSelector.addEventListener('change', function() {
        rootCauseEditor.setOption('mode', this.value);
        document.getElementById('root-cause-language-info').textContent = getModeDisplayName(this.value);
    });

    // Update hidden inputs before form submission
    document.querySelector('form').addEventListener('submit', function() {
        document.getElementById('Data').value = dataEditor.getValue();
        document.getElementById('RootCause').value = rootCauseEditor.getValue();
    });
});