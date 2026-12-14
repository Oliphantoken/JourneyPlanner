## Project lead: Huda (the developer).
She has experience leading and managing team projects

Scope: Blue Line only, with the Red Line as a stretch goal only if the Blue Line is finished by Day 6.

Stations: Marina, National Theatre, Iganmu, Alaba and Mile 2, subject to checking the list against current public sources.

Extension dates and submission format: 16/12/2026

Back end: C# ASP.NET Core minimal APIs.

Front end: Next.js. Note it is built with AI assistance.

Data store: PostgreSQL

Hosting: Neon, Render and Vercel, free tiers.

Repository visibility and licence: private, and any SheModelTech licensing rules.

Outage reporting: a working form, and designed seeding using sample data.

Freshness limits: 24 hours for outage reports (the plan's starting point), and a separate longer limit for permanent features such as "a lift exists".

Which sources can be Verified: official page and site visit count.

Which sources can fall under Reported: phone calls, photos, emails, form entries.

6/12/2026


Step-free: Lift, Ramp, StepFreeEntrance.

Not step-free: Escalator, Stairs. A footbridge is usually stairs, so mark it as not step-free unless a source says it has a ramp or lift.

Not part of routing: AccessibleToilet, StaffAssistance. They are shown on the station page only.

Observations use TPH inheritance. FacilityObservation and PlatformObservation extend an abstract Observation. The database also enforces the one-target rule through the discriminator.

## Database rules:
* "Stale" is computed, never stored.
* "Verified" requires an allowed source.
* CommunityReport is always "Reported", not a "Verified" source.
* No information means "Unknown", with Present set to null.
* New checks add a new observation. They never overwrite an old one.

13/12/2026


## Observation
* Records what we know about a facility or platform, such as "this lift exists" or "this platform is step-free".
* It's a snapshot at one moment, with a source and a date.
* It never ends. A newer observation replaces it for display, but the old one stays as history.
* It comes from curated sources: official page, site visit, phone call, photo or community.
* Its Verified label depends on the source rules (only OfficialPage and SiteVisit).
* It can target a facility or a platform.
* It sets the normal, baseline state, and the Verified, Reported, Stale or Unknown label comes from it.

## OutageReport
* Records that a facility is broken right now, such as "lift out of service".
* It covers a period, from ReportedAtUtc to ResolvedAtUtc.
* It's open while ResolvedAtUtc is empty, and it's marked resolved when fixed.
* It can come from an official source or from the public anonymous form.
* It can be sample data (IsSample) and carries an issue type.
* It targets a facility only.
* It temporarily overrides the baseline. Journey search uses the observations, then excludes facilities with an open, non-stale outage.

### Example
* A site visit records that Alaba has a lift (observation).
* The lift breaks, and a rider reports it (outage report, open).
* The lift is fixed, and the outage gets a ResolvedAtUtc. The observation was never changed.

## Seeding rules (Step 9)
- The seed loads structure only: the Blue Line, its five stations, and their order (Marina to Mile 2).
- No facility, platform, observation or outage report is seeded until it has a source and a date in the station data sheet. Anything missing stays Unknown.
- Any sample outage report added later must have IsSample = true and be labelled "sample data" in the interface.
- Stations are matched by Code (unique and permanent). The line is matched by Name.
- The seeder can run repeatedly without creating duplicates.
- The seeder updates names and the line colour, but it never reorders stations. A different order in the file stops the seed with an error.
- MinutesToNext stays empty until a real, sourced figure exists.
- Seeding runs in Development only, and never automatically in production.
- The station list, names, codes and colour are logged in the data sources document with source, date checked, and who confirmed them.

## API Rules
- The API returns small response shapes (DTOs), never database entities. This avoids circular references and keeps internal fields private.
- Stations are addressed by Code in URLs, not by database Id. Codes are permanent, and ids aren't.
- Enums are returned as text.
- An empty facility list means no data. The front end must show it as Unknown, never as "none" or "accessible".
- Errors use the standard problem details format with a plain-language message.