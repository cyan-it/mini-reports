## Spec review: Report comparison (`specs/002-demo-feature/spec.md`)

**Verdict:** Not ready (3 blockers, 4 major, 2 minor)

### Blockers
1. **Acceptance criteria**: The spec says users can *compare two reports* and *see the differences*, but not
   *what* is compared: the two report **definitions** (filters, grouping) or their **results** (rows per group
   with order count and amount). "How revenue changed" hints at results, but there is no scenario.
   - ❓ What is compared? (Proposal: the results, row by row per group key: amount A, amount B, difference
     in EUR and in %, plus the order counts; totals row at the bottom.)
2. **Data impact**: It is not said whether a comparison is a new thing that is **saved** (new table,
   schema change, a list of saved comparisons) or only **computed on the fly** when the user picks two reports.
   - ❓ Is a comparison stored? (Proposal: no. Computed on the fly, no schema change, nothing to publish.)
3. **Security / permissions**: "It would be great if the AI could help with comparisons too" can mean a new
   MCP tool, AI-written summaries in the UI, or nothing for now. Each leads to a different design, and any
   new MCP tool must stay read-only in this repo.
   - ❓ What may the AI do? (Proposal: out of scope for this feature. If wanted later: one read-only MCP tool
     `compare_reports(reportIdA, reportIdB)` that returns the same rows as the UI; it never creates, saves
     or publishes anything.)

### Major
1. **Error handling**: The spec does not say what happens when the two reports cannot be compared
   sensibly: different groupings (Region vs. Month), the same report picked twice, a report id that does
   not exist.
   - ❓ Must both reports have the same grouping? (Proposal: yes; otherwise show "Diese Berichte sind
     unterschiedlich gruppiert (Region / Monat) und können nicht verglichen werden." and no table.)
   - ❓ Same report twice or unknown id? (Proposal: a clear message, no crash, no table.)
2. **Edge cases**: Group keys that exist in only one report (e.g. a region with no orders in Q2), a base
   amount of 0 (percentage change undefined), and reports whose filters match no orders are not addressed.
   Drafts are not mentioned either.
   - ❓ Missing keys and zero base? (Proposal: missing side counts as 0; percentage shows "neu" when the
     base is 0; both empty → "Keine Bestellungen in beiden Berichten".)
   - ❓ May drafts be compared? (Proposal: yes, but a draft is marked with its "Entwurf" / "KI-Entwurf" badge.)
3. **User goal**: "Users" is vague. Who compares reports, and what decision does it support?
   - ❓ (Proposal: a human report reader in the web UI who wants to see how revenue changed between two
     periods or two filters, e.g. Q2 vs. Q3 by region, before publishing a new report.)
4. **Test approach**: There is nothing on how the comparison is verified.
   - ❓ (Proposal: unit tests for the comparison calculation (matching keys, missing keys, zero base,
     different groupings) test-first; a manual check of the page; MCP tests only if the AI part is in scope.)

### Minor
1. **Acceptance criteria**: "Look nice and be easy to use" is not testable.
   - ❓ (Proposal: one page "Berichte vergleichen" with two dropdowns and a table; the difference column
     shows a sign (+/−) and a color, not color alone.)
2. **Out of scope / Open questions**: There is no out-of-scope list and no open-questions section, so the
   unknowns above are hidden in one paragraph.
   - ❓ (Proposal: out of scope: saving comparisons, comparing more than two reports, export, charts,
     any MCP tool that writes. Move the answers of this review into "Resolved questions".)

### Checklist
| Item | Result |
|---|---|
| User goal | ⚠️ major |
| Acceptance criteria | ❌ blocker |
| Edge cases | ⚠️ major |
| Error handling | ⚠️ major |
| Security / permissions | ❌ blocker |
| Data impact | ❌ blocker |
| Test approach | ⚠️ major |
| Out of scope | ℹ️ minor |
| Open questions | ℹ️ minor |

---
⛔ **Gate:** I will not plan or implement this feature until you answer the questions
(or accept the proposed defaults) and reply **approved**.
