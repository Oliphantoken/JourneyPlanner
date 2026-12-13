Project lead: Huda (the developer). She has experience leading and managing team projects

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

Database rules:
* "Stale" is computed, never stored.
* "Verified" requires an allowed source.
* CommunityReport is always "Reported", not a "Verified" source.
* No information means "Unknown", with Present set to null.
* New checks add a new observation. They never overwrite an old one.

13/12/2026