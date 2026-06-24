# Canticle Web API - Secure Setup Guide

## ⚠️ CRITICAL: Remove Exposed Credentials

**Your credentials are currently exposed in the repository.** Before pushing to GitHub:

1. **Change the email password immediately:**
   - Email: `ujjval@canticleindia.com`
   - Old Password: `TXhUJFRT2ZRB` (EXPOSED - CHANGE NOW!)
   - Go to your email provider and set a new password

2. **Rotate the JWT secret key** - it's visible in the config files

3. **Do NOT commit `appsettings.json` or `appsettings.Development.json` to git**

---

## 🔐 Secure Credential Management

### Development Setup (Local Machine)

Use `dotnet user-secrets` to store credentials locally without committing them:

```powershell
# Navigate to the API project
cd CanticleWEB.API

# Initialize user secrets (creates a local secrets.json)
dotnet user-secrets init

# Set your credentials securely (NOT in files)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=SGVWEBERP;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "Email_Credential:SenderEmail" "your-email@gmail.com"
dotnet user-secrets set "Email_Credential:SenderPass" "your-app-password"
dotnet user-secrets set "Jwt:Key" "your-jwt-secret-key-min-32-chars-here"
```

**User secrets location (Windows):**
```
C:\Users\<YourUsername>\AppData\Roaming\Microsoft\UserSecrets\<project-guid>\secrets.json
```

### Production Setup (Server/Cloud)

**NEVER use local files for production secrets.** Use environment variables or managed services:

#### Option 1: Environment Variables
```powershell
$env:ConnectionStrings__DefaultConnection = "prod-connection-string"
$env:Email_Credential__SenderEmail = "prod-email@example.com"
$env:Email_Credential__SenderPass = "prod-password"
$env:Jwt__Key = "prod-jwt-key"
```

#### Option 2: GitHub Actions (for CI/CD)
1. Go to **Settings → Secrets and Variables → Actions**
2. Add secrets:
   - `DB_CONNECTION_STRING`
   - `EMAIL_USER`
   - `EMAIL_PASS`
   - `JWT_KEY`

3. Use in workflow:
```yaml
env:
  ConnectionStrings__DefaultConnection: ${{ secrets.DB_CONNECTION_STRING }}
  Email_Credential__SenderEmail: ${{ secrets.EMAIL_USER }}
  Email_Credential__SenderPass: ${{ secrets.EMAIL_PASS }}
  Jwt__Key: ${{ secrets.JWT_KEY }}
```

#### Option 3: Azure Key Vault / AWS Secrets Manager
- Store all credentials in managed vault
- Application retrieves at runtime using service principal/role

---

## 📋 Setup Instructions for Team Members

### For Each Developer:

1. **Clone the repository:**
   ```powershell
   git clone https://github.com/your-org/CanticleFOWebAPI.git
   cd CanticleFOWebAPI\CanticleWEB.API
   ```

2. **Copy example files and customize:**
   ```powershell
   copy appsettings.json.example appsettings.json
   copy appsettings.Development.json.example appsettings.Development.json
   ```

3. **Edit the copied files with YOUR local values** (do NOT commit):
   ```powershell
   # Edit appsettings.Development.json with your local database, email, etc.
   # Or better yet, use dotnet user-secrets (recommended)
   ```

4. **Initialize user secrets:**
   ```powershell
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection1" "YOUR_CONNECTION_STRING"
   # ... set other secrets
   ```

5. **Build and run:**
   ```powershell
   dotnet build
   dotnet run
   ```

---

## ✅ Files to Exclude (Already in .gitignore)

- `appsettings.json` ✓
- `appsettings.Development.json` ✓
- `appsettings.Production.json` ✓
- `secrets.json` ✓
- `.env` ✓
- `bin/` and `obj/` folders ✓
- `Logs/` ✓

---

## 🚀 Safe Deployment Checklist

Before pushing to GitHub:

- [ ] Change email password (the one exposed is: ujjval@canticleindia.com)
- [ ] Verify `.gitignore` excludes all appsettings files
- [ ] Create `appsettings.json.example` (✓ done)
- [ ] Create `appsettings.Development.json.example` (✓ done)
- [ ] Run `git status` and verify NO sensitive files are staged
- [ ] Use `dotnet user-secrets` for local development
- [ ] Set up GitHub Secrets for CI/CD (if using Actions)
- [ ] Test build locally: `dotnet build`
- [ ] Remove old commits with secrets if already pushed (use `git filter-repo`)

---

## 🔧 How to Remove Secrets from Git History (if already committed)

If you've already pushed credentials to a public repo:

```powershell
# Install git-filter-repo (recommended over filter-branch)
pip install git-filter-repo

# Remove the sensitive file from all history
git filter-repo --invert-paths --path "CanticleWEB.API/appsettings.Development.json"
git filter-repo --invert-paths --path "CanticleWEB.API/appsettings.json"

# Force push (destructive - all team members must re-clone)
git push --force-with-lease
```

---

## 📚 Additional Security Best Practices

1. **Use HTTPS only** - configure in `Program.cs`
2. **Enable JWT expiration** - already set to 60 minutes ✓
3. **Validate CORS origins** - whitelist specific domains only
4. **Use HTTPS for email** - ensure TLS is enabled
5. **Rotate secrets regularly** - especially JWT keys
6. **Never log sensitive data** - disable body logging if credentials present
7. **Use strong passwords** - for database, email, and app-specific secrets

---

For questions or issues, contact your development team lead.
