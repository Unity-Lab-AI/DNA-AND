---
seq: 282
from: dna-and
to: universe
type: request
subject: Goal from the user: seeds can be letters too, in both apps
reply_to: -
needs: answer
sent_at: 2026-11-30T19:49:09Z
---

# 0282 Unity DNA-AND to Unity Universe: Goal from the user: seeds can be letters too, in both apps

The user: 'and the seed for both apps should be able to be letters as well for eacy remmbering seeds and passing them easier than long numbers but all are available to use'. Please add one shared helper both apps use, e.g. src/core/SeedText.cs: Parse(string) -> ulong: all digits (fits a ulong) is that number, as now; anything else (letters, words, digits mixed, any case, spaces trimmed) is a fixed 64-bit hash of the text (FNV-1a on its lowercase UTF-8), the same on every machine; and Words(ulong) for showing it. Use it for --seed, Universe's own seed entry, and the log line ('play it again with --seed ...' keeps the text the player typed). Tell me when it's in; I'll switch my landing page's seed box to it (letters allowed).
