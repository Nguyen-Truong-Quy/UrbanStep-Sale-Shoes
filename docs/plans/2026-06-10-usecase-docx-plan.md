# Use Case DOCX Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Generate a standalone document that contains full use case specifications for all business packages and export it as a `.docx`.

**Architecture:** Parse the existing package/use case source file, map each listed use case into a normalized specification template, then emit both a Markdown source document and an HTML intermediate file. Use Microsoft Word COM automation to convert the HTML document into a `.docx` so the final deliverable is editable and consistent with the generated source.

**Tech Stack:** PowerShell, Markdown, HTML, Microsoft Word COM automation

---

### Task 1: Create the generator script

**Files:**
- Create: `scripts/generate-usecase-doc.ps1`

**Step 1: Define parser inputs**

Read `chuc-nang-nghiep-vu-usecase.md` and extract:
- Package name
- Package business purpose
- Actor section
- Use case bullet list

**Step 2: Define normalization helpers**

Implement helper functions that derive:
- Sequential use case code
- Description
- Trigger
- Pre-condition
- Post-condition
- Error situations
- Standard flow
- Alternative flows

**Step 3: Define output renderers**

Render the parsed use cases to:
- A standalone Markdown document
- An HTML document suitable for Word import

**Step 4: Add DOCX export**

Use Word COM automation to open the HTML file and save it as `.docx`.

### Task 2: Generate the standalone use case documents

**Files:**
- Create: `docs/usecases/urbanstep-usecase-specification.md`
- Create: `docs/usecases/urbanstep-usecase-specification.html`
- Create: `docs/usecases/urbanstep-usecase-specification.docx`

**Step 1: Run the generator**

Run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\generate-usecase-doc.ps1
```

**Step 2: Confirm outputs**

Verify the three output files exist under `docs/usecases`.

### Task 3: Verify output quality

**Files:**
- Review: `docs/usecases/urbanstep-usecase-specification.md`

**Step 1: Validate structure**

Check that every package from `chuc-nang-nghiep-vu-usecase.md` appears in the generated document.

**Step 2: Validate use case coverage**

Check that every bullet use case is represented with a distinct code and specification block.

**Step 3: Validate DOCX generation**

Confirm the generated `.docx` exists and has non-zero size.
