# Test script for JWT Authentication API

Write-Host "Testing JWT Authentication API" -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Green

# Test 1: Login
Write-Host "`n1. Testing Login..." -ForegroundColor Yellow
$loginBody = @{
    email = "test@example.com"
    password = "password123"
} | ConvertTo-Json

try {
    $loginResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" -Method POST -Body $loginBody -ContentType "application/json" -SessionVariable session
    Write-Host "✓ Login successful!" -ForegroundColor Green
    Write-Host "User: $($loginResponse.user.username) ($($loginResponse.user.email))" -ForegroundColor Cyan
    Write-Host "JWT Token (first 50 chars): $($loginResponse.jwtToken.Substring(0, [Math]::Min(50, $loginResponse.jwtToken.Length)))..." -ForegroundColor Cyan
    
    # Store JWT for later use
    $jwtToken = $loginResponse.jwtToken
    
} catch {
    Write-Host "✗ Login failed: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Test 2: Access protected endpoint
Write-Host "`n2. Testing Protected Endpoint..." -ForegroundColor Yellow
try {
    $headers = @{ Authorization = "Bearer $jwtToken" }
    $profileResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/user/profile" -Method GET -Headers $headers
    Write-Host "✓ Protected endpoint access successful!" -ForegroundColor Green
    Write-Host "Profile: $($profileResponse.username) - $($profileResponse.email)" -ForegroundColor Cyan
    
} catch {
    Write-Host "✗ Protected endpoint failed: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 3: Get refresh token from cookies and test refresh
Write-Host "`n3. Testing Refresh Token..." -ForegroundColor Yellow
try {
    # Extract refresh token from session cookies
    $refreshTokenCookie = $session.Cookies.GetCookies("http://localhost:5000") | Where-Object { $_.Name -eq "refreshToken" }
    
    if ($refreshTokenCookie) {
        Write-Host "Found refresh token cookie" -ForegroundColor Cyan
        
        # Test refresh token endpoint
        $refreshBody = @{
            refreshToken = $refreshTokenCookie.Value
        } | ConvertTo-Json
        
        $refreshResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/refresh-token" -Method POST -Body $refreshBody -ContentType "application/json"
        Write-Host "✓ Token refresh successful!" -ForegroundColor Green
        Write-Host "New JWT Token (first 50 chars): $($refreshResponse.jwtToken.Substring(0, [Math]::Min(50, $refreshResponse.jwtToken.Length)))..." -ForegroundColor Cyan
        
    } else {
        Write-Host "✗ No refresh token cookie found" -ForegroundColor Red
    }
    
} catch {
    Write-Host "✗ Refresh token failed: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Response: $($_.ErrorDetails.Message)" -ForegroundColor Red
}

# Test 4: Test logout
Write-Host "`n4. Testing Logout..." -ForegroundColor Yellow
try {
    $logoutResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/logout" -Method POST -WebSession $session
    Write-Host "✓ Logout successful!" -ForegroundColor Green
    Write-Host "Message: $($logoutResponse.message)" -ForegroundColor Cyan
    
} catch {
    Write-Host "✗ Logout failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`nTest completed!" -ForegroundColor Green
