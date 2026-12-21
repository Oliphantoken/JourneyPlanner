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


## API decisions (Step 10)

- The API returns small response types (DTOs), never database entities. This avoids circular references and keeps internal fields private.
- Stations are addressed by `Code` in URLs, not by database `Id`. Codes are permanent and ids are not.
- Station codes are matched case-insensitively, so `MAR` and `mar` return the same station.
- Station and station-list endpoints are read-only. Reads use `AsNoTracking`.
- Endpoints are grouped under `/api/stations` and kept in `Endpoints/StationEndpoints.cs`, so `Program.cs` stays small.
- `GET /api/stations` returns the line's stations in sequence order, with the line name and colour.
- `GET /api/stations/{code}` returns the station, its lines, its platforms and its facilities. It doesn't yet include observations or status labels, which come in Step 11.
- Enum values are returned as text.
- Property names in JSON use camelCase.
- An empty `platforms` or `facilities` list means no data. The front end must show this as Unknown, never as "none" or "accessible".
- An unknown station code returns a 404 in the standard problem details format, with a plain-language message such as "No station with code 'X'."
- The API holds no personal data, and nothing in these responses identifies a person.
- Request examples are kept in `stations.http` and summarised in the README under "API".

## Status label rules (Step 11)

- The only labels are Verified, Reported, Stale and Unknown. The app never shows a bare "accessible".
- Stale is computed when data is read and is never stored.
- Freshness limits: 90 days for facility and platform data, 48 hours for outage reports. Both are set in `appsettings.json` under `Freshness`, not hard-coded.
- A limit is inclusive: evidence exactly 90 days old (or an outage exactly 48 hours old) is still fresh. One minute older is Stale.
- Facility labels are chosen from observations in this order:
  1. The newest fresh Verified observation gives Verified.
  2. Otherwise the newest fresh Reported observation gives Reported.
  3. If observations exist but all are older than the limit, the label is Stale. The result keeps the last source, date, age and value.
  4. If there are no usable observations, the label is Unknown.
- Observations with status Unknown never count as evidence.
- Verified is allowed only from OfficialPage or SiteVisit. If a Verified observation has any other source, the service treats it as Reported. The database constraint already blocks this, so this is a second layer.
- Conflict rule: if a fresh Reported observation is newer than the latest fresh Verified one and their `Present` values differ, the label is Reported and the result is flagged as a conflict.
- Observations or outage reports dated in the future are ignored.
- Outage labels: an open official outage (OfficialPage or SiteVisit) is Verified. An open community outage is Reported. Any other origin is treated as a community report.
- An open outage older than 48 hours is Stale, is shown with its age, and does not exclude the facility from routing.
- Only open, non-stale outages affect routing.
- A resolved outage is not an outage. It's kept for history and has no label.
- The service is pure logic: it takes plain input records and an injected clock, and it never reads the database.
- Every rule above has an automated test, including both sides of each time limit.

## Labels in the station API (Step 12)

- Each facility and each platform in `GET /api/stations/{code}` carries a `status` object: label, reason, source, checkedAtUtc, ageHours, present and hasConflict.
- A facility or platform with no usable evidence returns label Unknown with reason NoEvidence. It is never omitted and never shown as "none".
- Platform observations carry no `Present` value, so platform labels never have a conflict flag.
- Each facility also carries an `outages` list of open outages only, each with label, reason, reportedAtUtc, ageHours, issue, isSample and affectsRouting. Resolved outages are not returned.
- Outage notes are not returned by this endpoint.
- A sample outage returns `isSample: true`, and the interface must label it "sample data".
- All label text comes from the status service. The endpoint adds no wording of its own.
- Observations and outages are loaded in a fixed number of queries for the whole station, not one query per facility.
- Enums are returned as text and ages as whole hours.


## Journey search (Step 13)

- A journey on one line is the stations between the two ends, in travel order. There are no transfers.
- Every journey has three legs: EnterStation, Ride, ExitStation. Step-free labels attach to the station legs in Step 14.
- Direction text comes from the data ("towards" the last or first station on the line), never hard-coded.
- Ride time is the sum of sourced MinutesToNext values and is null if any segment is missing. It is never estimated.
- MinutesToNext belongs to the lower-sequence station of each pair, so both directions use the same figures.
- Station codes are case-insensitive. Missing or identical codes return 400. Unknown stations, or no shared line, return 404 in problem details format with a plain-language message.
- The planner is pure logic with no database access, and has tests for all 20 station pairs.

## Real station data (Step 14)

- Source: the "Lagos Transit Accessibility Data Sheets (Completed Desk Audit, through 2026)", Sheet A, Blue Line. The original sheet is kept in docs/sources/.
- All records use the new source type DeskAudit, which can never be Verified. Their stored status is Reported, or Unknown for Alaba.
- Check date: 1 December 2026. The sheet gives only the month, so the day is set to the first and the observation note says so.
- Alaba is stored as Unknown, because the sheet tags it stale and needs a live lift check. Stale is never stored.
- Verified keeps the research document's meaning: supported by the desk audit or source, not a guarantee of current operation. Wording must say "listed in station records; current operating status not confirmed" and never "lift working now".
- Only facts the sheet states are seeded. Lift counts, platforms, levels, journey times and station areas are not seeded.
- Level boarding and station caveats are stored as station notes, each with its own source, status and date.
- Outage expiry stays at 48 hours. The research suggests 72 hours, and the team may revisit this.
- Because every record is Reported or Unknown, no journey can be Verified until a site visit or official page is recorded.

## Journey step-free finding (Step 15)

- Only the origin and destination stations are assessed. On one line the intermediate stations are not entered. The ride itself is not assessed, and level boarding is a station note.
- Only lifts and ramps count. Other facility types are ignored.
- A station takes the weakest label among its lifts and ramps (Verified, Reported, Stale, Unknown, strongest first). A journey takes the weakest label of its two stations.
- Outcomes, best to worst: Documented, NeedsCheck, Unknown, NoSuitableRoute. A journey takes the worst one.
- NoSuitableRoute only when fresh Verified or Reported evidence says a lift or ramp is not present, or an open, non-stale outage affects it. Stale or unknown evidence never blocks a route. It asks for a check, or says the information is unavailable.
- This rule is deliberately cautious. Any blocked lift or ramp blocks the station, because the data doesn't say which combinations form a complete path. This can be refined later.
- Documented means "listed in station records as of this date", never "working now". No outcome or label is called "accessible".
- A conflict between records is flagged and does not change the label.


## Directions and messages (Step 16)

- All wording comes from fixed templates filled from data. There is no free text and no AI in this step. The templates are the fallback for later AI rewording.
- Wording never says "accessible" or "working now". A Documented outcome reads "listed in station records", and every guide ends with a sentence saying it is not a live check.
- Directions have three steps: start at the origin, take the line in the stated direction for N stops, and get off at the destination. Ride minutes appear only when sourced.
- Lifts and ramps are listed in a step using the research sheet's own location wording. Stations with Unknown or blocked findings list no facilities.
- Messages are Warning (open outage, facility not present), Caution (stale, unknown, conflict, no facility records, detour notes) or Info (source and date, other notes). Messages about the same issue at one station are grouped, such as "lift and ramp".
- Every station gets a source line: label, source and check date.
- Every station note is shown with its own label, source and date.
- Dates read like "1 December 2026".
- `stepFree=false` returns a route-only guide with no messages.
- Names for data transfer types use a capital-letter `DTO` suffix.

## Backend support for the screens (Step 17)

- The UI shows the stored label. Desk-audit stations show "Reported" and Alaba shows "Unknown".
- Only the one real route per search is shown. There is no alternate-elevator route, because no data supports one.
- The OpenRoute AI panel and its button are removed from the prototype until the AI step.
- Station names stay as stored, such as "Marina", with no "Station" suffix.
- Stations have an Area, copied from the research sheet. The station list returns each station's area, label, step-free outcome, open outage count and a sample-outage flag, using the same rules as a journey.
- Journey directions have a title and a body for each step. The wording says "elevator", never "lift", to match the research sheet and the screens.
- Outage reporting and the Reports screens are part of the prototype (Steps 18 and 22).

## Outage reports (Step 18)

- Reports are anonymous. There is no name, contact detail or account.
- The server sets the time, the origin (always CommunityReport) and the sample flag. The sender can't choose them.
- Only elevators, ramps and step-free entrances can be reported.
- A traveller's note is optional and at most 300 characters. It is stored but never returned by any endpoint. Notes that look like an email address or a phone number are rejected.
- Submissions are limited to 5 per 10 minutes per sender, kept in memory only. Nothing about the sender is stored.
- The Reports list shows open reports, newest first, up to 100. Stale ones stay in the list, labelled Stale. Resolved ones don't appear.
- Reports are resolved by changing the database row. There is no public way to close a report.
- A sample outage on Marina's elevator is available for demos. It is off by default, marked as sample, and never real evidence.
- StepFreeEntrance now counts as a step-free facility, matching the FacilityType documentation.


## Reports and the web app (Step 19)

- Only outages confirmed by an official page or a site visit block a route. A community report shows as a Caution message ("unconfirmed report") and never changes a journey's outcome.
- Outage reports from travellers are saved to the app through the API. The Reports screens must say the report is saved to the app and is not sent to the operator. The copy says 48 hours until a report goes stale, not 72.
- "Operator-confirmed" wording is used only for outages with an official origin, such as the sample outage.
- The "Which elevator?" choices use the research sheet's location wording.
- The web app lives in RoutePlanner/web, built with Next.js, TypeScript and plain CSS. Colours, type sizes, spacing and radii come from the OpenRoute design system file.
- The browser calls the API directly, which keeps the per-sender rate limit working. The API allows the web app's address through CORS.
- The font family isn't in the design file, so the system font is used until one is chosen.

## Plan journey and results screens (Step 20)

- The journey form is a plain HTML form that opens /journey?from=..&to=..&stepFree=.. , so results can be bookmarked and shared, and the form works without JavaScript.
- Ticking the box asks for step-free information. Unticked returns the route only. The label uses the design system's wording, "Prefer step-free access: Highlight lifts, ramps and access gaps", because the app highlights access information and does not filter routes. The button uses the design system's "Search routes".
- The results card shows the label as text (Verified, Reported, Stale or Unknown), an outcome phrase, the guide headline, and each station's source and check date.
- Warnings and cautions are always visible and name their severity in text. Informational notes sit in an openable "Station notes" section.
- The alternate-elevator route and the "Not shown as step-free" card are not built, because no data supports them.
- The route map is a schematic, with a cross on stations that have an outage confirmed by an official page or a site visit.
- Station rows are not links yet. "View directions" opens a placeholder until Step 21.

## Route details, Stations and Station details (Step 21)

- Route details shows the three guide steps with titles, the stations on the route (each linking to its station page), and the same access summary as the results card.
- The Stations screen shows each station's area, its trust label, and an open-outage chip when reports exist. A sample outage says "Sample".
- Station details shows the station's label and outcome, any open outages, then every record (elevators, ramps, platforms, station notes). Each record shows its own label, source and check date.
- A record with no usable evidence shows Unknown with "No source available". Nothing is inferred.
- "Operator-confirmed" appears only for outages with an official origin. Community reports read "Unconfirmed community report" and say they do not block routes.
- Notes that travellers write on reports are never shown.
- "Lift" is shown as "Elevator", matching the research sheet. The design's static banner still says "lift or ramp", which Designer 2 should settle.
- The "Report an elevator issue" button opens the Reports page until Step 22 adds the form.


## Reports screens (Step 22)

- Submitting the form saves a real community report through the API. The copy says so: the report is saved in the app, shown as an unconfirmed community report, marked stale after 48 hours, and not sent to the operator.
- The form has no prefilled sample text. It asks for a station, an issue, a facility and an optional description of at most 300 characters, with a counter. The description is kept private by the API and never shown to other travellers.
- Contact details in the description are rejected, and the form shows the API's plain-language message next to the field.
- The facility list shows the station's elevators, ramps and step-free entrances, using the research sheet's location wording. It is labelled "Which facility?" because ramps can be reported too.
- After saving, the page shows a confirmation, moves keyboard focus to its heading, and offers "View reports" and "Report another issue".
- The Reports tab lists only the reports this traveller saved in this browser session, with their own text. They are kept in session storage and disappear when the tab closes. Times show as local date and time, not "Just now".
- The station page's "Report an elevator issue" button opens the form with that station chosen.
- GET /api/outage-reports isn't used by any screen yet.


## Deployment (Step 24)

- The database is Neon (free), the API is a Docker web service on Render (free), and the web app is on Vercel (Hobby).
- The API uses Neon's pooled connection. The one-off migration uses the direct connection.
- Secrets live only in the Render and Vercel settings. Nothing secret is committed.
- The API reads the original visitor address from the proxy headers, so the report rate limit works per visitor.
- The station data seed runs on startup only when Seed:RunOnStartup is true. It is switched on for the first deploy and off afterwards. Sample outages stay off in production.
- The free plans have cold starts. Open the API address a minute before any demo.