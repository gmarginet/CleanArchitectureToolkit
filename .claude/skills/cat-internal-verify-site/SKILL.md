---
name: cat-internal-verify-site
description: Crawl the published GitHub Pages site and report broken pages, files and anchors. Only run it when the owner asks for it, because it sends thousands of requests.
argument-hint: "[--external]"
disable-model-invocation: true
allowed-tools: Bash(node .claude/skills/cat-internal-verify-site/check-links.mjs:*), PowerShell(node .claude/skills/cat-internal-verify-site/check-links.mjs:*)
---

# Link check

Run the link checker against the published site at https://cat.marginet.be/.

It crawls both sides of the site:
- the released docs at the root, built from `master`,
- the preview of the `development` branch under `/next/`.

The crawler reaches the preview through the version switch in the top bar. The switch and the link in the banner of the preview carry a `data-version-switch` attribute. The crawler follows them, but a 404 behind them is on purpose: the other side does not have that page, such as a module that is only on `development`. It lists those under "Switch links to a page the other side does not have" and does not count them as broken.

A real broken link in the preview is reported, while the work is still on `development`.

## Before you run
- It checks what is published, not your working tree. The latest push of `master` and `development` must be published first. If there are unpushed commits, tell the owner and ask if they still want to run it.
- Never push for the owner.

## Steps
1. Run `node .claude/skills/cat-internal-verify-site/check-links.mjs`. Add `--external` when the owner asks for external links too.
2. Wait for it to finish. A full crawl takes a while.
3. Group the findings: broken pages, broken files, broken anchors, and external links if checked. Say for each one whether it is in the released docs or in the preview (`/next/`).
4. For each finding, find the source file in the repo that holds the link, when you can. A finding in the released docs comes from `master`, one in the preview from `development`.
5. Report the findings. Do not fix anything unless the owner asks.

## Notes
- Anchors count both `id="..."` and `name="..."`.
- GitHub Pages answers 503 or 429 when the crawl goes too fast. The script retries those a few times with a growing wait. A 503 that is still in the report after that is worth a second look with a single request before you call it broken.
- With `--external` the script skips learn.microsoft.com API pages and shields.io badges.
- If everything is fine, say so in one line.
