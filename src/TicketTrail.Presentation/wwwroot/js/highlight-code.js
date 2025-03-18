document.addEventListener('DOMContentLoaded', function() {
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
            regex: /^\s*(?:<!DOCTYPE html>|<html|<body|<head)/i,
            mode: 'htmlmixed'
        },
        xml: {
            regex: /^\s*(?:<\?xml|<[a-zA-Z][a-zA-Z0-9]*(?:\s+[a-zA-Z][a-zA-Z0-9]*:[a-zA-Z][a-zA-Z0-9]*=|\s+xmlns:|\s+xmlns=))/i,
            mode: 'xml'
        },
        yaml: {
            regex: /^\s*(?:---\s*$|[\w\-]+:\s+(?:[\w\-]+|[>|])(?:$|\s))/m,
            mode: 'yaml'
        },
        dockerfile: {
            regex: /^\s*(?:FROM|MAINTAINER|RUN|CMD|LABEL|EXPOSE|ENV|ADD|COPY|ENTRYPOINT|VOLUME|USER|WORKDIR|ARG|ONBUILD|STOPSIGNAL|HEALTHCHECK|SHELL)\s+/im,
            mode: 'dockerfile'
        },
        bash: {
            regex: /^\s*(?:#!\/bin\/(?:ba)?sh|function\s+\w+\s*\(\)|export\s+\w+=|source\s+|alias\s+|if\s+\[\[|for\s+\w+\s+in)/m,
            mode: 'shell'
        },
        powershell: {
            regex: /^\s*(?:#|<#|function\s+\w+-\w+|param\(|Get-\w+|Set-\w+|Write-\w+|New-\w+|ForEach-Object|Where-Object)/m,
            mode: 'powershell'
        },
        logs: {
            regex: /^\s*(?:\d{4}-\d{2}-\d{2}|\[\d{1,2}\/\w{3}\/\d{4}|\d{1,2}:\d{2}:\d{2}|\w{3}\s+\d{1,2}\s+\d{1,2}:\d{2}:\d{2}|\d{1,2}\/\d{1,2}\/\d{2,4}\s+\d{1,2}:\d{2}:\d{2})/m,
            mode: 'shell'
        },
        sql: {
            regex: /^\s*(?:SELECT|INSERT|UPDATE|DELETE|CREATE|ALTER|DROP|TRUNCATE|GRANT|REVOKE|COMMIT|ROLLBACK|WITH|EXEC|EXECUTE|CALL|MERGE)\s+/im,
            mode: 'text/x-sql'
        },
        javascript: {
            regex: /(?:const|let|var|function\s+\w+\s*\(|class\s+\w+\s*\{|import\s+.+\s+from|export\s+|async\s+function|=>|document\.)/m,
            mode: 'javascript'
        },
        typescript: {
            regex: /(?:interface\s+\w+|type\s+\w+\s*=|namespace\s+\w+|implements\s+\w+|private\s+\w+:\s*\w+|public\s+\w+:\s*\w+)/m,
            mode: 'text/typescript'
        },
        python: {
            regex: /^\s*(?:import\s+\w+|from\s+[\w.]+\s+import|def\s+\w+\s*\(|class\s+\w+(?:\s*\([\w.]+\))?\s*:|@\w+|if\s+__name__\s*==\s*('|")__main__\1:)/m,
            mode: 'python'
        },
        java: {
            regex: /(?:package\s+[\w.]+;|import\s+[\w.]+;|public\s+(?:class|interface|enum)\s+\w+|@Override|class\s+\w+\s+(?:extends|implements))/m,
            mode: 'text/x-java',
            verify: function(code) {
                if (code.includes('console.log') || code.includes('document.') || code.includes('window.')) {
                    return false;
                }
                return true;
            }
        },
        csharp: {
            regex: /(?:using\s+[\w.]+;|namespace\s+[\w.]+|(?:public|private|protected|internal)\s+(?:class|interface|enum|struct|record)\s+\w+|(?:public|private|protected|internal)\s+(?:static\s+)?\w+(?:<[\w,\s]+>)?\s+\w+\s*\(|get;|set;|async\s+Task)/m,
            mode: 'text/x-csharp',
            verify: function(code) {
                const csharpIndicators = [
                    /\b(?:string|int|bool|var|decimal|float|double|char|byte|sbyte|short|ushort|uint|long|ulong)\b/g,
                    /\bnamespace\b/g,
                    /\b(?:public|private|protected|internal)\b/g,
                    /\busing\s+[\w.]+;/g,
                    /\bclass\s+\w+/g,
                    /\bstatic\s+void\s+Main\b/g,
                    /\b(?:get|set);\b/g,
                    /\basync\s+Task\b/g,
                    /\bConsole\.Write(?:Line)?\b/g,
                    /\bnew\s+\w+(?:<[\w,\s]+>)?\(/g,
                    /\bList<\w+>\b/g,
                    /\bDictionary<[\w,\s]+>\b/g
                ];

                let csharpScore = 0;
                csharpIndicators.forEach(regex => {
                    const matches = code.match(regex);
                    if (matches) csharpScore += matches.length;
                });

                const jsIndicators = [
                    /\b(?:const|let|var)\s+\w+\s*=/g,
                    /\bconsole\.log\b/g,
                    /\bdocument\.\w+\b/g,
                    /\bwindow\.\w+\b/g,
                    /=>\s*{/g,
                    /function\s*\(/g,
                    /\$\('#/g
                ];

                let jsScore = 0;
                jsIndicators.forEach(regex => {
                    const matches = code.match(regex);
                    if (matches) jsScore += matches.length;
                });

                return csharpScore > 3 && csharpScore > jsScore;
            }
        },
        go: {
            regex: /^\s*(?:package\s+\w+|import\s+\(|import\s+"|func\s+\w+|type\s+\w+\s+struct|go\s+func)/m,
            mode: 'go'
        },
        rust: {
            regex: /(?:fn\s+\w+\s*\(|let\s+mut\s+\w+|use\s+[\w:]+;|struct\s+\w+|impl\s+\w+|pub\s+fn|match\s+\w+|Option<|Result<)/m,
            mode: 'rust'
        },
        nginx: {
            regex: /^\s*(?:server|location|http|events|worker_processes|upstream|proxy_pass|listen|root|index|server_name)/m,
            mode: 'nginx'
        },
        markdown: {
            regex: /^\s*(?:#{1,6}\s+|\*\s+|\d+\.\s+|\*\*|__|\[.*\]\(.*\)|```)/m,
            mode: 'markdown'
        },
        css: {
            regex: /^\s*(?:@media|@import|@keyframes|\.|#|\*|body|html|div|span|a|p|h[1-6])\s*\{/m,
            mode: 'css'
        },
        properties: {
            regex: /^\s*[\w.-]+\s*=\s*.*?\$/m,
            mode: 'properties'
        }
    };

    function createEditorToolbar(editorId, editorInstance) {
        const toolbar = document.createElement('div');
        toolbar.className = 'editor-toolbar';
        toolbar.innerHTML = `
            <div class="editor-toolbar-content">
                <div class="editor-language-selector">
                    <div class="dropdown">
                        <button class="btn dropdown-toggle" type="button" id="\${editorId}-language-dropdown" data-bs-toggle="dropdown" aria-expanded="false">
                            <i class="bi bi-code-square"></i>
                            <span id="${editorId}-current-language">Текст</span>
                        </button>
                        <ul class="dropdown-menu" aria-labelledby="${editorId}-language-dropdown">
                            <li><a class="dropdown-item" data-mode="text" href="#">Текст</a></li>
                            <li><a class="dropdown-item" data-mode="application/json" href="#">JSON</a></li>
                            <li><a class="dropdown-item" data-mode="javascript" href="#">JavaScript</a></li>
                            <li><a class="dropdown-item" data-mode="htmlmixed" href="#">HTML</a></li>
                            <li><a class="dropdown-item" data-mode="xml" href="#">XML</a></li>
                            <li><a class="dropdown-item" data-mode="yaml" href="#">YAML</a></li>
                            <li><a class="dropdown-item" data-mode="shell" href="#">Shell/Logs</a></li>
                            <li><a class="dropdown-item" data-mode="python" href="#">Python</a></li>
                            <li><a class="dropdown-item" data-mode="text/x-java" href="#">Java</a></li>
                            <li><a class="dropdown-item" data-mode="text/x-csharp" href="#">C#</a></li>
                            <li><a class="dropdown-item" data-mode="go" href="#">Go</a></li>
                            <li><a class="dropdown-item" data-mode="nginx" href="#">Nginx Config</a></li>
                            <li><a class="dropdown-item" data-mode="powershell" href="#">PowerShell</a></li>
                            <li><a class="dropdown-item" data-mode="dockerfile" href="#">Dockerfile</a></li>
                            <li><a class="dropdown-item" data-mode="text/x-sql" href="#">SQL</a></li>
                            <li><a class="dropdown-item" data-mode="rust" href="#">Rust</a></li>
                            <li><a class="dropdown-item" data-mode="text/typescript" href="#">Typescript</a></li>
                            <li><a class="dropdown-item" data-mode="properties" href="#">Properties/Config</a></li>
                            <li><a class="dropdown-item" data-mode="css" href="#">CSS</a></li>
                            <li><a class="dropdown-item" data-mode="markdown" href="#">Markdown</a></li>
                        </ul>
                    </div>
                </div>
                <div class="editor-status">
                    <span style="display: none;" class="auto-detected-value" id="\${editorId}-detected-language"></span>
                </div>
            </div>
        `;

        setTimeout(() => {
            const dropdownItems = toolbar.querySelectorAll('.dropdown-item');
            dropdownItems.forEach(item => {
                item.addEventListener('click', function(e) {
                    e.preventDefault();
                    const mode = this.getAttribute('data-mode');
                    editorInstance.setOption('mode', mode);
                    document.getElementById(`${editorId}-current-language`).textContent = this.textContent;
                });
            });

            const formatBtn = document.getElementById(`${editorId}-format-btn`);
            formatBtn.addEventListener('click', function() {
                try {
                    const mode = editorInstance.getOption('mode');
                    const content = editorInstance.getValue();

                    if (mode === 'application/json' || mode === 'javascript') {
                        try {
                            const formatted = JSON.stringify(JSON.parse(content), null, 2);
                            editorInstance.setValue(formatted);
                        } catch (e) {
                        }
                    }
                } catch (e) {
                    console.error('Error formatting code:', e);
                }
            });

            const toggleLineNumbers = document.getElementById(`${editorId}-toggle-line-numbers`);
            toggleLineNumbers.addEventListener('click', function() {
                const currentValue = editorInstance.getOption('lineNumbers');
                editorInstance.setOption('lineNumbers', !currentValue);
            });

            const toggleTheme = document.getElementById(`${editorId}-toggle-theme`);
            toggleTheme.addEventListener('click', function() {
                const currentTheme = editorInstance.getOption('theme');
                const newTheme = currentTheme === 'monokai' ? 'default' : 'monokai';
                editorInstance.setOption('theme', newTheme);

                const icon = this.querySelector('i');
                if (newTheme === 'monokai') {
                    icon.classList.remove('bi-sun');
                    icon.classList.add('bi-moon');
                } else {
                    icon.classList.remove('bi-moon');
                    icon.classList.add('bi-sun');
                }
            });
        }, 100);

        return toolbar;
    }

    function detectLanguage(code) {
        if (!code || code.trim() === '') return 'text';

        const firstPassLanguages = ['csharp', 'html', 'python', 'markdown', 'yaml', 'dockerfile'];
        for (const lang of firstPassLanguages) {
            const config = patterns[lang];
            if (config.regex.test(code)) {
                if (config.verify && !config.verify(code)) {
                    continue;
                }
                return config.mode;
            }
        }

        const scores = {};

        for (const [lang, config] of Object.entries(patterns)) {
            if (firstPassLanguages.includes(lang)) continue;

            if (config.regex.test(code)) {
                scores[lang] = scores[lang] || 1;

                const matches = code.match(config.regex);
                if (matches) {
                    scores[lang] += Math.min(matches.length, 5);
                }

                if (config.verify && !config.verify(code)) {
                    scores[lang] = 0;
                }
            }
        }

        if (code.includes("using System;") || /\bnamespace\s+[\w.]+/.test(code)) {
            scores['csharp'] = (scores['csharp'] || 0) + 5;
        }

        if (code.includes("document.addEventListener") || code.includes("function(") || code.includes("() =>")) {
            scores['javascript'] = (scores['javascript'] || 0) + 3;
        }

        if (code.includes("public static void main(String[] args)")) {
            scores['java'] = (scores['java'] || 0) + 5;
        }

        if (code.includes("def __init__(self") || code.includes("if __name__ == '__main__'")) {
            scores['python'] = (scores['python'] || 0) + 5;
        }

        let bestLang = 'text';
        let highestScore = 0;

        for (const [lang, score] of Object.entries(scores)) {
            if (score > highestScore) {
                highestScore = score;
                bestLang = lang;
            }
        }

        return highestScore > 0 ? patterns[bestLang].mode : 'text';
    }

    function getModeDisplayName(mode) {
        const modeNames = {
            'javascript': 'JavaScript',
            'text/typescript': 'TypeScript',
            'application/json': 'JSON',
            'text/x-java': 'Java',
            'text/x-csharp': 'C#',
            'text/x-sql': 'SQL',
            'htmlmixed': 'HTML',
            'xml': 'XML',
            'yaml': 'YAML',
            'shell': 'Shell/Bash',
            'powershell': 'PowerShell',
            'python': 'Python',
            'go': 'Go',
            'rust': 'Rust',
            'nginx': 'Nginx',
            'dockerfile': 'Dockerfile',
            'markdown': 'Markdown',
            'css': 'CSS',
            'properties': 'Properties',
            'text': 'Plain Text'
        };
        return modeNames[mode] || mode;
    }

    const dataEditorContainer = document.getElementById('code-editor');
    dataEditorContainer.className = 'modern-editor-container';

    const dataEditorDiv = document.createElement('div');
    dataEditorDiv.className = 'editor-content';
    dataEditorContainer.appendChild(dataEditorDiv);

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

    const dataToolbar = createEditorToolbar('data', dataEditor);
    dataEditorContainer.insertBefore(dataToolbar, dataEditorDiv);

    const dataInput = document.getElementById('Data');
    if (dataInput.value) {
        dataEditor.setValue(dataInput.value);
        setTimeout(() => {
            const detectedMode = detectLanguage(dataInput.value);
            dataEditor.setOption('mode', detectedMode);
            document.getElementById('data-current-language').textContent = getModeDisplayName(detectedMode);
            document.getElementById('data-detected-language').textContent = getModeDisplayName(detectedMode);
        }, 50);
    }

    if (!dataInput.value) {
        dataEditor.setValue("Поставете тук проблемни логове или код...");
        dataEditor.setOption("placeholder", "Поставете тук проблемни логове или код...");

        dataEditor.on("focus", function() {
            if (dataEditor.getValue() === "Поставете тук проблемни логове или код...") {
                dataEditor.setValue("");
            }
        });

        dataEditor.on("blur", function() {
            if (dataEditor.getValue().trim() === "") {
                dataEditor.setValue("Поставете тук проблемни логове или код...");
            }
        });
    }

    let dataDetectionTimeout;
    dataEditor.on('change', function() {
        clearTimeout(dataDetectionTimeout);
        dataDetectionTimeout = setTimeout(() => {
            const content = dataEditor.getValue();
            if (content.length > 10) {
                const detectedMode = detectLanguage(content);
                dataEditor.setOption('mode', detectedMode);
                document.getElementById('data-detected-language').textContent = getModeDisplayName(detectedMode);
                document.getElementById('data-current-language').textContent = getModeDisplayName(detectedMode);
                document.getElementById('Data').value = dataEditor.getValue();
            }
        }, 500);
    });

    document.querySelector('form').addEventListener('submit', function(event) {
        event.preventDefault();

        document.getElementById('Data').value = dataEditor.getValue();

        this.submit();
    });
});
