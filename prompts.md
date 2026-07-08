# AI Prompts and Judgement Calls

This document captures significant prompts and key decisions made during the development of the Flight Status Tracker, as required by the assignment guidelines.

## Tool Used

- **IDE-integrated AI**: GitHub Copilot in VS Code (Implementation Planning Agent + Code generation)

## Prompt Log

### 1. Initial Planning Prompt
**Context**: Starting from the assignment brief with no starter code.

**Prompt**: "Create an implementation plan for the Flight Status Tracker challenge" (provided full requirements text)

**AI Role**: Used the Implementation Planning Agent to ask clarifying questions about:
- Frontend choice (Plain HTML/JS selected for zero build tooling)
- Test framework (xUnit selected)
- Project location
- Stub data strategy (deterministic by flight number)
- Solution structure (3-project: Core + Api + Tests)

**Outcome**: Generated a structured 5-phase implementation plan with test cases, code snippets, and architecture decisions.

### 2. Solution Scaffolding
**Prompt**: "Implement all phases"

**AI Role**: Created the full .NET solution structure, all source files, test files, and documentation based on the approved plan.

### 3. Provider Vocabulary Design
**Decision**: Chose distinct vocabularies for each provider to make normalisation non-trivial:
- AeroTrack: SCREAMING_CASE (`ON_SCHEDULE`, `LATE`, `CANCELLED`, `REROUTED`)
- QuickFlight: Title Case (`Punctual`, `Behind Schedule`, `Not Operating`, `Alternate Landing`)

**Reasoning**: Different naming conventions demonstrate the normalisation layer's value and make it clear which provider supplied the data.

### 4. 15-Minute Rule Implementation
**Decision**: The normaliser applies time-based classification BEFORE vocabulary mapping when actual times are available.

**Reasoning**: Actual departure/arrival times are more accurate than status strings (which may be stale). If a flight departed 10 minutes late but the provider still says "LATE", the 15-minute rule correctly classifies it as OnTime.

**Exception**: Cancelled and Diverted statuses bypass the time check entirely (a cancelled flight has no actual times to compare).

### 5. Merge Strategy
**Decision**: When timestamps are equal, prefer AeroTrack (first provider).

**Reasoning**: AeroTrack provides richer data (terminal, gate, delay reason). In a tie-breaker scenario, the more detailed source gives better user experience.

### 6. Frontend Status Mapping
**Decision**: Map enum integer values (0-4) in JavaScript rather than string comparison.

**Reasoning**: .NET's default JSON serialization for enums outputs integers. This avoids adding `JsonStringEnumConverter` complexity and keeps the API response compact.

## Key Architectural Decisions

| Decision | Rationale |
|----------|-----------|
| Separate Core library | Domain logic testable without HTTP infrastructure |
| `IEnumerable<IFlightStatusProvider>` DI | Open/Closed principle - add providers without modifying endpoint |
| `Task.WhenAll` for providers | Parallel queries reduce latency |
| `WebApplicationFactory` for integration tests | Tests the full middleware pipeline |
| Static files via `UseStaticFiles()` | No separate server needed; fully offline |
| `DateOnly` for date parameter | Semantic correctness - flights are date-scoped, not time-scoped |
| Record types for models | Immutability, value equality, concise syntax |

## Critical Reflection on AI Usage

### What Worked Well

1. **Planning phase was highly effective**: The AI's structured questioning approach (frontend choice, test framework, project structure) led to a coherent plan before any code was written. This prevented rework.

2. **Boilerplate generation**: The AI excelled at scaffolding repetitive code — project files, DI registration, test structure. This saved significant time on low-risk, high-volume work.

3. **Test coverage**: The AI generated comprehensive test cases covering happy paths, edge cases, and error scenarios. The 44 tests all passed on first run, indicating the generated logic was internally consistent.

4. **Pattern consistency**: Once the architectural pattern was established (interface → stub → normaliser → merger), the AI maintained consistency across all files without drift.

### What Required Human Judgement

1. **Port conflict resolution**: The AI initially set port 5000 which conflicted with an existing process. It also missed adding `UseDefaultFiles()` middleware, causing a 404 on the root URL. These runtime environment issues required iterative debugging that the AI couldn't anticipate from code alone.

2. **15-minute rule precedence**: The spec says "within 15 minutes" but doesn't clarify whether time-based or vocabulary-based classification takes priority. I chose time-based as authoritative (actual data > label). This is a domain judgement an AI can suggest but a developer must validate.

3. **Merge tie-breaker**: The spec doesn't define behaviour when both providers have identical timestamps. The decision to prefer AeroTrack (richer data) was a UX judgement.

4. **Enum serialization trade-off**: Chose integer enums in JSON (simpler backend) over string enums (more readable API). This is a trade-off between developer experience and API consumer experience that the AI surfaced but a human should decide.

### What AI Got Wrong / Limitations

1. **Static file middleware ordering**: The AI initially only added `UseStaticFiles()` without `UseDefaultFiles()`, which means the root URL returned 404. This is a common .NET middleware ordering gotcha that the AI should have caught given the frontend requirement.

2. **Process management**: The AI couldn't detect that a previous process was still holding the port. Runtime state awareness is beyond its capability.

3. **Over-reliance on plan**: The AI executed the plan linearly without validating intermediate steps in the browser. A human developer would typically test after each phase.

### Lessons Learned

- AI is excellent as a **first-draft generator** but requires human validation at integration boundaries (middleware ordering, port binding, cross-cutting concerns).
- The **planning-first approach** (spec.md → plan → implement) significantly reduced rework compared to jumping straight to code.
- AI-generated tests provide confidence but can create a false sense of completeness — they test what was built, not necessarily what *should* have been built.
- For a challenge like this, AI reduced implementation time from hours to minutes, but the **debugging and environment issues** still required human-in-the-loop iteration.

## SDLC Phases Where AI Was Used

| Phase           | AI Contribution                                           | Human Contribution                    |
|-----------------|-----------------------------------------------------------|---------------------------------------|
| Analysis        | Structured requirements into spec.md                      | Validated scope and assumptions       |
| Design          | Architecture diagram, component breakdown                 | Confirmed patterns and trade-offs     |
| Implementation  | Generated all source files, tests, frontend               | Reviewed, fixed middleware ordering   |
| Testing         | 44 unit + integration tests generated                     | Validated test meaningfulness         |
| Documentation   | README, prompts.md, spec.md                               | Added critical reflection             |
| Debugging       | Suggested fixes for port/process issues                   | Identified root causes from errors    |

