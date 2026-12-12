# Specification sources

HTML sources of `docs/AutoHandel-dokumentacja.pdf` (Polish). One file per part; `style.css` holds the print layout.
Edit the HTML, then rebuild the PDF (two passes: the second one fills in the page numbers of the table of contents).

```powershell
pip install pypdfium2
python docs/spec/build.py docs/spec/src docs/spec/out
python docs/spec/build.py docs/spec/src docs/spec/out pass2
Copy-Item docs/spec/out/AutoHandel-dokumentacja.pdf docs/
```

Requirements: Google Chrome (headless print to PDF; another path via the `CHROME` environment variable) and the
Inter font installed. `docs/spec/out/` is a build folder and is ignored by Git.

When the content changes, raise the version on the cover and in the document record (`00_front.html`), add a row to
the change history and update the footer in `style.css`.
