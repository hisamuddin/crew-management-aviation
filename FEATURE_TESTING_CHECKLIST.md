# FEATURE_TESTING_CHECKLIST.md - Feature Development Verification

## 🔴 CRITICAL: Never Mark Feature as COMPLETE Until ALL Tests Pass!

---

## 📋 Quick Reference Checklist

Before submitting a feature, use this quick checklist:

### Code Implementation
```
☐ Code compiles without errors
☐ Follows .claude/memory/MEMORY.md conventions
☐ Uses patterns from .claude/skills/SKILLS.md
☐ No hardcoded values
☐ Handles errors properly
```

### Build & Startup
```
☐ dotnet build -c Debug succeeds
☐ API (dotnet run) starts without errors
☐ Frontend (npm run dev) starts without errors
☐ Gateway is running
```

### Backend API Testing (Terminal)
```
☐ Health check: GET /health → 200 OK
☐ New endpoint: GET/POST /api/endpoint → correct status code
☐ Error test: Invalid input → 4xx status code (not 500)
☐ Security test: No auth → 401 Unauthorized
☐ Database: Data persisted correctly
```

### Browser Testing (API)
```
☐ Swagger UI: http://localhost:52010/swagger/index.html loads
☐ New endpoint appears in Swagger
☐ Try it out: Works with valid data
☐ Try it out: Rejects invalid data with 4xx error
☐ Response JSON is valid
```

### Browser Testing (Frontend)
```
☐ Frontend: http://localhost:3000 loads
☐ Component renders (no JS errors)
☐ F12 → Console: No red error messages
☐ F12 → Network: API calls show up
☐ API responses are 2xx status codes
```

### User Interaction
```
☐ Form submission works
☐ Form validation works (invalid input rejected)
☐ Error messages are user-friendly (not technical)
☐ Loading states display properly
```

### Security
```
☐ Protected endpoints require JWT token
☐ Invalid tokens get 401 error
☐ No sensitive data in logs
☐ No hardcoded passwords/secrets
☐ CORS working (no CORS errors in console)
```

### Performance
```
☐ API response time < 500ms
☐ No excessive database queries
☐ No memory leaks visible
```

### Code Quality
```
☐ No commented-out code
☐ No console.log() statements
☐ Comments explain "why"
☐ TypeScript types are correct
☐ No build warnings (except net7.0 EOL)
```

---

## 🔍 Detailed Testing Steps

### Step 1: Terminal - Test API Response
```powershell
# Test health
$response = Invoke-WebRequest -Uri "http://localhost:52010/health" -UseBasicParsing
Write-Host $response.StatusCode  # Should be 200
Write-Host $response.Content     # Should be valid JSON

# Test your endpoint
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/your-feature" -UseBasicParsing
Write-Host $response.StatusCode
Write-Host $response.Content
```

✅ **Pass**: Status code is 200/201/etc, JSON is valid

---

### Step 2: Terminal - Test Error Handling
```powershell
# Test with invalid input
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/your-feature?id=invalid" -UseBasicParsing -ErrorAction SilentlyContinue
Write-Host $response.StatusCode  # Should be 400, 404, or 422 (NOT 500)
Write-Host $response.Content     # Should have error message
```

✅ **Pass**: Returns 4xx status (not 5xx), has error message

---

### Step 3: Terminal - Test Authentication
```powershell
# Test without token
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/protected" -UseBasicParsing -ErrorAction SilentlyContinue
Write-Host $response.StatusCode  # Should be 401

# Test with invalid token
$headers = @{ "Authorization" = "Bearer invalid" }
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/protected" -Headers $headers -UseBasicParsing -ErrorAction SilentlyContinue
Write-Host $response.StatusCode  # Should be 401
```

✅ **Pass**: Protected endpoints return 401 for missing/invalid tokens

---

### Step 4: Browser - Open Swagger UI
1. Go to: **http://localhost:52010/swagger/index.html**
2. Look for your new endpoint
3. Click "Try it out"
4. Click "Execute"

✅ **Pass**: Endpoint appears, works, returns correct response

---

### Step 5: Browser - Check API Response
1. Open DevTools: **F12**
2. Go to **Network** tab
3. Call your feature
4. Look for your API call
5. Click it → **Response** tab

✅ **Pass**: 
- Status code is 2xx (200, 201, etc.)
- Response is valid JSON
- Data looks correct

---

### Step 6: Browser - Check for Errors
1. Open DevTools: **F12**
2. Go to **Console** tab
3. Interact with your component
4. Look for red error messages

✅ **Pass**: No red error messages in console

---

### Step 7: Browser - Test Component
1. Go to: **http://localhost:3000**
2. Navigate to your component
3. Try normal usage
4. Try error scenarios (invalid input, missing data)

✅ **Pass**:
- Component renders
- User interactions work
- Error messages display
- No JavaScript crash

---

### Step 8: Security Check
1. Check authentication (if required)
2. Check input validation
3. Check error messages don't expose internals
4. Check no hardcoded secrets in code

✅ **Pass**: All security requirements met

---

## 📊 Testing Summary Template

Use this when you're ready to mark a feature complete:

```markdown
# Feature: [Feature Name]

## Testing Completed
- [x] Code compiles
- [x] API endpoint works
- [x] Error handling working
- [x] Security validated
- [x] Frontend component working
- [x] User interactions working
- [x] No console errors
- [x] No unhandled exceptions
- [x] Performance acceptable
- [x] All checks passed

## Test Results
- Terminal Health Check: ✅ 200 OK
- API Response: ✅ Valid JSON, correct status
- Error Handling: ✅ Returns 4xx errors
- Swagger UI: ✅ Endpoint visible and working
- Frontend Component: ✅ Renders and functions
- No JS Errors: ✅ Console clean
- Database: ✅ Data saved correctly

## Verification Checklist
- [x] Backend
- [x] Frontend
- [x] Security
- [x] Performance
- [x] Code Quality

## Status: ✅ READY FOR MERGE
```

---

## ⚠️ Common Mistakes to Avoid

| Mistake | Impact | Fix |
|---------|--------|-----|
| Only tested in Swagger, not in frontend | Frontend calls fail | Test in browser with real UI |
| Tested success case only, not error cases | Users see crashes on errors | Test invalid input, missing data |
| Forgot to check security | Authentication bypassed | Test without token, with invalid token |
| Committed with console.log() | Code clutter | Remove all console.log() before commit |
| Tested only on clean database | Fails with real data | Test with existing data, duplicates |
| Didn't check CORS | Frontend gets blocked | Test from frontend URL, check console |
| API works but returns 500 on error | Users see no error message | Test error case, check error handling |

---

## 🚀 Ready to Commit?

Only when ALL of the following are true:

✅ All code checks pass  
✅ All backend tests pass  
✅ All frontend tests pass  
✅ All security checks pass  
✅ All performance checks pass  
✅ Code follows conventions  
✅ No console errors/logs  
✅ All checklist items checked  

**Then**: Commit, push, create PR, mark as complete!

---

**Remember**: A thorough test now saves hours of debugging later! 🎯
