# FireCom Simulator — Design Bible

## 1. Product Vision

FireCom is a realistic fire communications and dispatch simulator.

The player operates from a regional fire communications centre. They receive incident information, allocate appliances, monitor radio traffic, manage escalating incidents, and maintain regional coverage.

The simulation continues independently of the player.

---

## 2. Core Design Principles

### Operational realism

The simulation should reflect credible fire communications procedures, appliance availability, response assignments, incident escalation, and resource constraints.

### Emergent incidents

Incidents should evolve based on conditions rather than following only predetermined scripts.

### Data-driven configuration

Stations, appliances, incident types, response plans, weather effects, and regional procedures should be stored as configurable data wherever practical.

### Dispatcher perspective

The player interacts through communications and CAD systems. The player does not manually drive appliances or control firefighters directly.

### Realism with usability

Procedures should be authentic, but repetitive administrative steps may be simplified where they do not create useful decisions.

---

## 3. Initial Setting

The initial game region will be fictional but inspired by New Zealand.

This allows realistic terminology and operating conditions without reproducing an actual fire district.

The region will eventually contain:

- urban areas
- suburban areas
- industrial areas
- rural communities
- highways
- rail lines
- forests
- rivers
- an airport
- specialist response stations

---

## 4. Version 0.1 Scope

Version 0.1 will contain:

- simulation date and time
- pause and simulation speed controls
- three fire stations
- five appliances
- two incident types
- automatically generated incidents
- appliance assignment
- appliance travel
- incident resolution
- appliance return to station
- basic incident and appliance lists
- simple two-dimensional map

Version 0.1 will not contain:

- interactive emergency calls
- voice communications
- detailed fire behaviour
- weather
- multiplayer
- manually driven vehicles
- three-dimensional firefighting

---

## 5. Core Gameplay Loop

1. The simulation generates an incident.
2. The incident enters the CAD queue.
3. The player reviews the available information.
4. The player assigns an appropriate appliance.
5. The appliance responds to the incident.
6. The incident may remain stable, escalate, or resolve.
7. The appliance becomes available or returns to station.
8. Regional coverage is recalculated.

---

## 6. Simulation Systems

The initial architecture will include:

- Simulation Manager
- World Clock
- Station Manager
- Appliance Manager
- Incident Manager
- Dispatch Manager
- Travel System
- CAD Interface

Future systems may include:

- weather
- traffic
- caller behaviour
- radio communications
- crew fatigue
- fire behaviour
- water supply
- mutual aid
- multi-agency coordination

---

## 7. Simulation Time

The world clock owns the authoritative simulation date and time.

Required capabilities:

- start and pause the simulation
- advance simulated time
- support multiple simulation speeds
- progress across hours, days, months, and years
- notify other systems when time advances
- expose the current simulation date and time
- remain independent from the user interface

Initial simulation speeds:

- Paused
- 1×
- 5×
- 20×
- 60×

---

## 8. Initial Data Model

### Station

- unique identifier
- name
- location
- district
- appliance assignments

### Appliance

- unique identifier
- callsign
- appliance type
- home station
- current location
- current status
- operational capabilities

### Incident

- unique identifier
- incident type
- location
- priority
- creation time
- current status
- assigned appliances
- required capabilities

---

## 9. Initial Appliance Statuses

- AvailableAtStation
- AvailableMobile
- Assigned
- Responding
- OnScene
- Returning
- OutOfService

---

## 10. Initial Incident Statuses

- AwaitingDispatch
- Dispatched
- ResponseEnRoute
- ResourcesOnScene
- UnderControl
- Resolved
- Closed

---

## 11. Development Rules

- Build one working feature at a time.
- Commit each meaningful feature to Git.
- Keep simulation logic separate from the user interface.
- Avoid hard-coded station and incident names.
- Do not add a system until the current milestone works.
- Prefer simple, testable code over unnecessary frameworks.