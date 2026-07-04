# QUICK_START_TESTING.md - 5-Minute Testing Guide

## 🚀 Quick Start: Test Your Feature in 5 Minutes

After you add a feature, follow this quick guide to verify it works:

---

## Phase 1: Terminal Tests (2 minutes)

### Test 1: Health Check
```powershell
$response = Invoke-WebRequest -Uri "http://localhost:52010/health" -UseBasicParsing
$response.StatusCode  # Should be 200
```
✅ **Pass**: Returns 200

---

### Test 2: Your Endpoint (Valid Input)
```powershell
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/your-endpoint" -UseBasicParsing
$response.StatusCode  # Should be 200 or 201
$response.Content | ConvertFrom-Json  # Should be valid JSON
```
✅ **Pass**: Returns 200/201 with valid JSON

---

### Test 3: Your Endpoint (Invalid Input)
```powershell
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/your-endpoint?id=invalid" -UseBasicParsing -ErrorAction SilentlyContinue
$response.StatusCode  # Should be 400, 404, or 422 (NOT 500)
```
✅ **Pass**: Returns 4xx (not 500)

---

## Phase 2: Browser Tests (3 minutes)

### Test 4: Swagger UI
1. Open: **http://localhost:52010/swagger/index.html**
2. Find your endpoint
3. Click "Try it out"
4. Click "Execute"

✅ **Pass**: Works and returns correct response

---

### Test 5: Component Rendering
1. Open: **http://localhost:3000**
2. Navigate to your component
3. Open DevTools: **F12**
4. Go to **Console** tab
5. Look for red error messages

✅ **Pass**: No red errors in console

---

### Test 6: API Call from Browser
1. In DevTools, go to **Network** tab
2. Interact with your component
3. Look for your API request
4. Click it → **Response** tab

✅ **Pass**: Response shows 2xx status and valid data

---

## 🆘 If Any Test Fails

### Status Code 500 (Server Error)
- Check API logs in Terminal 2
- Look for exception messages
- Fix the bug in Program.cs or Controllers.cs
- Restart API (Ctrl+C then `dotnet run`)
- Re-test

### JavaScript Error in Console
- Check for red error messages in F12 Console
- Fix TypeScript/React code
- Save file (hot reload should work)
- Refresh browser
- Re-test

### CORS Error in Console
- Add frontend URL to `AllowedOrigins` in appsettings.json
- Restart API
- Re-test

### No Data in Response
- Check Database: `sqlcmd -S LAPTOP-NIJ2TH19 -E -Q "SELECT * FROM YourTable"`
- Verify EF Core is saving correctly
- Check Services.cs logic

---

## ✅ All Tests Passed?

Great! Now:
1. Commit: `git commit -m "feat: Add your feature"`
2. Push: `git push origin feature-branch`
3. Create PR
4. Mark as COMPLETE ✅

---

## 📚 Need More Details?

- **Full Workflow**: See `AGENTS.md` → "Feature Development & Testing Workflow"
- **Full Checklist**: See `FEATURE_TESTING_CHECKLIST.md`
- **Code Patterns**: See `.claude/skills/SKILLS.md`
- **Team Rules**: See `.claude/memory/MEMORY.md`

---

**Remember**: Test thoroughly before committing! Better to spend 5 minutes testing now than 2 hours debugging later. 🚀
