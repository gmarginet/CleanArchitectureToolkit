"""PostToolUse hook for the Write and Edit tools.

Warns Claude when a file in the repository holds CRLF line endings.
.gitattributes stores text as LF, and only *.ps1, *.cmd and *.bat are CRLF.
The hook only warns. It never changes the file.
"""

import json
import os
import sys

CRLF_EXTENSIONS = {".ps1", ".cmd", ".bat"}
BINARY_EXTENSIONS = {".png", ".jpg", ".jpeg", ".gif", ".ico", ".snk", ".nupkg"}


def main():
    data = json.loads(sys.stdin.buffer.read().decode("utf-8"))
    path = (data.get("tool_input") or {}).get("file_path") or ""
    project = os.environ.get("CLAUDE_PROJECT_DIR") or data.get("cwd") or ""
    if not path or not project:
        return 0

    full = os.path.normcase(os.path.abspath(path))
    root = os.path.normcase(os.path.abspath(project))
    try:
        if os.path.commonpath([full, root]) != root:
            return 0
    except ValueError:
        # Another drive than the project.
        return 0

    extension = os.path.splitext(full)[1].lower()
    if extension in CRLF_EXTENSIONS or extension in BINARY_EXTENSIONS:
        return 0

    try:
        with open(full, "rb") as file:
            content = file.read()
    except OSError:
        return 0

    count = content.count(b"\r\n")
    if count == 0:
        return 0

    message = (
        f"{path} has {count} CRLF line endings. .gitattributes stores this file as LF. "
        "Write it again with LF, and check with git diff --stat that the diff is not the whole file."
    )
    output = {
        "systemMessage": f"CRLF warning: {os.path.basename(path)} has {count} CRLF line endings.",
        "hookSpecificOutput": {
            "hookEventName": "PostToolUse",
            "additionalContext": message,
        },
    }
    sys.stdout.write(json.dumps(output))
    return 0


if __name__ == "__main__":
    sys.exit(main())
