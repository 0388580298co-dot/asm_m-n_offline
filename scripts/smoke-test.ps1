param([string]$BaseUrl = "https://localhost:7043")
$ErrorActionPreference = "Stop"
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = { $true }
function Assert($condition, $message) { if (-not $condition) { throw "FAIL: $message" }; Write-Host "PASS: $message" -ForegroundColor Green }
Write-Host "AI Study Hub API smoke test: $BaseUrl" -ForegroundColor Cyan
$health = Invoke-RestMethod "$BaseUrl/health"
Assert ($health.status -eq "healthy") "Health endpoint"
$courses = Invoke-RestMethod "$BaseUrl/api/courses?page=1&pageSize=5"
Assert ($courses.items.Count -gt 0) "Public course listing returns seeded courses"
$login = Invoke-RestMethod "$BaseUrl/api/auth/login" -Method Post -ContentType "application/json" -Body (@{email="student@aistudyhub.local";password="StudyHub@2026"} | ConvertTo-Json)
Assert (-not [string]::IsNullOrWhiteSpace($login.accessToken)) "Student login returns access token"
$headers = @{Authorization="Bearer $($login.accessToken)"}
$me = Invoke-RestMethod "$BaseUrl/api/auth/me" -Headers $headers
Assert ($me.email -eq "student@aistudyhub.local") "Authenticated profile"
$courseId = $courses.items[0].id
try { Invoke-RestMethod "$BaseUrl/api/courses/$courseId/enroll" -Method Post -Headers $headers | Out-Null } catch { if ($_.Exception.Response.StatusCode.value__ -ne 409) { throw } }
$lessons = Invoke-RestMethod "$BaseUrl/api/courses/$courseId/lessons" -Headers $headers
Assert ($lessons.Count -gt 0) "Enrolled student can read lessons"
$progress = Invoke-RestMethod "$BaseUrl/api/courses/$courseId/progress" -Headers $headers
Assert ($progress.totalLessons -gt 0) "Student progress endpoint"
$discussion = Invoke-RestMethod "$BaseUrl/api/courses/$courseId/discussion" -Headers $headers
Assert ($null -ne $discussion) "Course discussion endpoint"
$logout = Invoke-RestMethod "$BaseUrl/api/auth/logout" -Method Post -Headers $headers -ContentType "application/json" -Body (@{refreshToken=$login.refreshToken} | ConvertTo-Json)
Assert ($logout.message -match "đăng xuất") "Logout revokes refresh token"
Write-Host "All smoke tests passed." -ForegroundColor Green
