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

    function createLanguageIndicator(container, detectedMode) {
        const indicator = document.createElement('div');
        indicator.className = 'language-indicator';
        indicator.innerHTML = `
            <div class="language-badge">
                <i class="fas fa-code"></i>
                <span>${getModeDisplayName(detectedMode)}</span>
            </div>
        `;
        container.appendChild(indicator);
        return indicator;
    }

    $('#dataModal').on('shown.bs.modal', function () {
        const viewerContainer = document.getElementById('data-viewer');

        viewerContainer.innerHTML = '';

        const code = window.logs || '';

        viewerContainer.className = 'code-viewer-container';

        const codeViewerDiv = document.createElement('div');
        codeViewerDiv.className = 'editor-content';
        viewerContainer.appendChild(codeViewerDiv);

        const detectedMode = detectLanguage(code);

        createLanguageIndicator(viewerContainer, detectedMode);

        const codeViewer = CodeMirror(codeViewerDiv, {
            value: code,
            mode: detectedMode,
            theme: 'monokai',
            lineNumbers: true,
            readOnly: true,
            lineWrapping: true,
            matchBrackets: true,
            styleActiveLine: false,
            scrollbarStyle: 'native',
            viewportMargin: Infinity
        });

        setTimeout(() => {
            codeViewer.refresh();
        }, 10);
    });

    const style = document.createElement('style');
    style.textContent = `
        .code-viewer-container {
            position: relative;
            display: flex;
            flex-direction: column;
            height: 100%;
            border-radius: 4px;
            overflow: hidden;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
        }

        .language-indicator {
            position: absolute;
            top: 8px;
            right: 8px;
            z-index: 10;
        }

        .language-badge {
            display: flex;
            align-items: center;
            gap: 5px;
            background-color: rgba(0, 0, 0, 0.7);
            color: #fff;
            padding: 5px 10px;
            border-radius: 4px;
            font-size: 12px;
            font-weight: 500;
        }

        .editor-content {
            flex: 1;
            overflow: auto;
            min-height: 300px;
        }

        .editor-content .CodeMirror {
            height: auto;
            min-height: 300px;
            font-family: 'Fira Code', monospace;
            font-size: 14px;
        }

        #dataModal .modal-body {
            padding: 0;
        }

        #dataModal .modal-content {
            overflow: hidden;
        }
    `;
    document.head.appendChild(style);
});