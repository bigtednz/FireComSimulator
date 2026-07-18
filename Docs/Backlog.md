# FireCom Development Backlog

## Current Milestone

### FC-M01 — Simulation Core

Goal: Create a controllable simulation clock and the management layer that will coordinate future systems.

---

## Ready

### FC-001 — On-screen simulation clock
Priority: High  
Estimate: 1–2 hours  
Status: Ready

Acceptance criteria:

- Current simulation date and time are visible in the Game window.
- Display updates from `WorldClock`.
- Display does not contain its own time logic.
- No Console logging is required for normal operation.

---

### FC-002 — Pause and speed controls
Priority: High  
Estimate: 1–2 hours  
Status: Ready

Acceptance criteria:

- Player can select Paused, 1×, 5×, 20× and 60×.
- Selected speed is visibly identified.
- Controls call methods on `WorldClock`.
- Simulation time stops completely while paused.

---

### FC-003 — Simulation Manager
Priority: High  
Estimate: 2 hours  
Status: Blocked by FC-001 and FC-002

Acceptance criteria:

- A `SimulationManager` component exists.
- It references the authoritative `WorldClock`.
- It exposes simulation state to future systems.
- It does not duplicate clock logic.
- Missing dependencies produce a clear Unity error.

---

## Completed

### FC-000 — Project foundation
Status: Complete

- Git repository created.
- GitHub remote connected.
- Unity project created under `Game`.
- Unity-generated cache folders excluded from Git.
- VS Code configured.
- FireCom design bible created.
- Initial `WorldClock` implemented.
- Date progression implemented.
- Pause and simulation speeds implemented.

---

## Later Milestones

### FC-M02 — Fire Service Resources

- Station data model.
- Appliance data model.
- Appliance status model.
- Initial three stations and five appliances.

### FC-M03 — Incident Engine

- Incident data model.
- Incident lifecycle.
- Two initial incident types.
- Basic incident generation.

### FC-M04 — Dispatch Loop

- Select available appliance.
- Assign appliance to incident.
- Respond, arrive, resolve and return.
- Update appliance and incident statuses.

### FC-M05 — Initial CAD Interface

- Incident queue.
- Appliance status list.
- Basic map.
- Event timeline.