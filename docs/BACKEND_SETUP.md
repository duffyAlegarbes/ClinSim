# Turning on accounts (Supabase)

ClinSim runs without accounts. This one-time setup, about 15 minutes, adds sign-in, classes and sync using a free Supabase project. The app stays on GitHub Pages and talks to Supabase directly.

## 1. Create the project

1. Sign up at https://supabase.com and create a **new, empty** project. Use it only for ClinSim.
2. Region: **Southeast Asia (Singapore)** is the closest to the Philippines.
3. Save the database password in a password manager. The app does not need it.

## 2. Create the database

In the dashboard open **SQL Editor**. For each file in [supabase/migrations/](../supabase/migrations/), in number order, paste the whole file and press **Run**. Each must finish without an error. Run each file once. Is the project already running with 0001 to 0004? Then run only [0005_hardening.sql](../supabase/migrations/0005_hardening.sql); it is safe to run again.

## 3. Sign-in settings

Under **Authentication**:

1. **URL Configuration**
   - Site URL: `https://duffyalegarbes.github.io/ClinSim/account`
   - Redirect URLs: add `https://duffyalegarbes.github.io/ClinSim/**` and, for development, `http://localhost:5086/**`
2. **Sign In / Providers → Email**: set the minimum password length to 8.
3. **Email confirmation.** Choose one:
   - **Small pilot:** turn **Confirm email** off. Nobody has to open an email, but nobody proves they own the address either. Instructors should check the class list against their own.
   - **Real use:** leave it on and set up **custom SMTP** (a school mail account works). Supabase's built-in mailer only sends to the project's own team members, so without SMTP your students get no confirmation or password reset emails.

## 4. Connect the app

In **Project Settings → API Keys** copy the project URL and the **publishable** key into [wwwroot/data/backend.json](../wwwroot/data/backend.json):

```json
{
  "url": "https://YOUR-PROJECT.supabase.co",
  "publishableKey": "sb_publishable_..."
}
```

These two values are meant to be public. The database checks every request. **Never** put the secret key (`sb_secret_...` or `service_role`) in this file or anywhere in the repository: it skips all checks. A unit test fails if you do.

Commit and push. The site updates by itself.

## 5. Make the first admin

Create your own account on the site's Account page, then run this in the SQL Editor with your email:

```sql
update public.profiles set role = 'admin' where email = 'you@school.edu.ph';
```

After that, approve instructors on the app's **Admin** page. Check that each person really teaches at the school: instructors see their students' names, numbers and emails.

## Before real students use it

- The school's data protection officer reviews the [privacy notice](../Pages/Privacy.razor): name the school, add a contact, confirm how long data is kept.
- Free projects **pause after about a week without use**. Open the dashboard and press **Restore** before class. While it is paused, the app keeps working and saves on the device.
- Free projects have no automatic backups to rely on. Export the gradebook at the end of each grading period.

## How the rules are enforced

- Every table has row-level security, and the app's role can only read. Every change goes through a database function that checks who is asking.
- Sign-up cannot set a role. Only an admin can.
- An attempt cannot be changed after it is uploaded.
- `node tools/test-database.mjs` runs all the migrations on a real Postgres in memory and checks these rules. `node tools/smoke-accounts.mjs` runs the whole flow in a browser. Neither needs a Supabase account.

ClinSim's simulations run in the student's browser, so someone with programming skills could send an invented action log. Treat case results as practice evidence, and use supervised sessions for high-stakes marks. Quiz answers are graded on the server.
