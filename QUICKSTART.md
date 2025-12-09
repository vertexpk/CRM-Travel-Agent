# CRM Travel Agent - Quick Start Guide

## 🚀 Quick Setup (5 Minutes)

### Step 1: Build and Run

```bash
cd "/workspaces/CodeUpdates/CRM Travel Agent"
dotnet restore
dotnet build
dotnet run
```

### Step 2: Access the Application

Open your browser and navigate to:
- **HTTPS**: https://localhost:5001
- **HTTP**: http://localhost:5000

### Step 3: Default Login Credentials

The system comes pre-seeded with test accounts:

#### Admin Account
- **Email**: admin@travelcrm.com
- **Password**: Admin123!
- **Access**: Full system access

#### Sub-Admin Accounts
1. Sales Manager
   - **Email**: sales.manager@travelcrm.com
   - **Password**: Sales123!
   - **Department**: Sales

2. Support Manager
   - **Email**: support.manager@travelcrm.com
   - **Password**: Support123!
   - **Department**: Support

#### Assignee Accounts
1. John Smith (Sales)
   - **Email**: john.smith@travelcrm.com
   - **Password**: John123!

2. Sarah Johnson (Sales)
   - **Email**: sarah.johnson@travelcrm.com
   - **Password**: Sarah123!

3. Mike Wilson (Support)
   - **Email**: mike.wilson@travelcrm.com
   - **Password**: Mike123!

4. Emily Davis (Support)
   - **Email**: emily.davis@travelcrm.com
   - **Password**: Emily123!

## 📋 Initial Configuration

### Email Configuration (Optional)

Edit `appsettings.json`:

```json
"Email": {
  "SmtpHost": "smtp.gmail.com",
  "SmtpPort": "587",
  "SmtpUser": "your-email@gmail.com",
  "SmtpPassword": "your-app-password",
  "FromEmail": "your-email@gmail.com"
}
```

**For Gmail:**
1. Enable 2-Factor Authentication
2. Generate App Password
3. Use App Password in configuration

### WhatsApp Configuration (Optional)

Edit `appsettings.json`:

```json
"WhatsApp": {
  "ApiUrl": "https://graph.facebook.com/v17.0",
  "ApiKey": "your-whatsapp-business-api-key",
  "PhoneNumberId": "your-phone-number-id"
}
```

**Popular WhatsApp Providers:**
- Twilio WhatsApp API
- Meta WhatsApp Business Platform
- MessageBird
- Vonage

## 🎯 Features Overview

### Dashboard
- View ticket metrics and statistics
- Monitor team performance
- Track SLA compliance
- Quick access to recent tickets

### Ticket Management
- Create tickets manually or automatically via email/WhatsApp
- Assign tickets to team members
- Add notes and track history
- Set priorities and SLA deadlines

### User Management
- Create Sub-Admins (Admin only)
- Create Assignees (Admin & Sub-Admin)
- Manage departments
- Track individual performance

### Analytics
- Top performers ranking
- Department-wise statistics
- Resolution time analysis
- Ticket trends over time

## 🔧 Common Tasks

### Creating a New Department

1. Navigate to Departments → Create
2. Enter department name and description
3. Click Save

### Adding a New User

**As Admin:**
1. Navigate to Users → Create
2. Fill in user details
3. Select role (Sub-Admin or Assignee)
4. Select department
5. Click Create

**As Sub-Admin:**
1. Navigate to Users → Create
2. Fill in user details
3. Role is automatically set to Assignee
4. Department is your assigned department
5. Click Create

### Processing Incoming Messages

**Email Webhook:**
```bash
POST /api/webhooks/email
Content-Type: application/json

{
  "from": "customer@example.com",
  "subject": "Flight booking inquiry",
  "body": "I need help booking a flight"
}
```

**WhatsApp Webhook:**
```bash
POST /api/webhooks/whatsapp
Content-Type: application/json

{
  // Provider-specific webhook format
}
```

### Adding Chatbot Responses

1. Navigate to Settings → Knowledge Base (TODO: Create this page)
2. Click "Add New Entry"
3. Enter question and answer
4. Optionally assign to department
5. Save

## 📊 Sample Data Included

The system comes pre-loaded with:
- 4 Departments (Sales, Support, Billing, Operations)
- 1 Admin user
- 2 Sub-Admins
- 4 Assignees
- 3 Sample tickets with different statuses
- 3 Knowledge base entries
- Ticket notes and history

## 🐛 Troubleshooting

### Database Issues

**Reset Database:**
```bash
# Delete the database file
rm crmtravelagent.db

# Restart the application
dotnet run
```

The database will be automatically recreated and seeded.

### Port Already in Use

Edit `Properties/launchSettings.json` to change ports:
```json
"applicationUrl": "https://localhost:5002;http://localhost:5001"
```

### Missing Dependencies

```bash
dotnet restore
dotnet clean
dotnet build
```

## 🔐 Security Notes

⚠️ **Important for Production:**

1. **Change Default Passwords**: All seeded passwords should be changed
2. **Implement Authentication**: Add ASP.NET Core Identity
3. **Use Password Hashing**: Replace plain-text passwords with BCrypt/Argon2
4. **Enable HTTPS**: Use valid SSL certificates
5. **Secure API Keys**: Use Azure Key Vault or similar
6. **Add Input Validation**: Implement comprehensive validation
7. **Rate Limiting**: Add rate limiting for webhooks
8. **CORS Policy**: Configure appropriate CORS settings

## 📈 Performance Tips

### For Production Deployment

1. **Use PostgreSQL/SQL Server**: Replace SQLite with enterprise database
   ```bash
   dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
   ```

2. **Enable Response Caching**:
   ```csharp
   builder.Services.AddResponseCaching();
   app.UseResponseCaching();
   ```

3. **Add Redis Cache**:
   ```bash
   dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
   ```

4. **Use CDN**: Serve static files from CDN

5. **Enable Compression**:
   ```csharp
   builder.Services.AddResponseCompression();
   ```

## 🧪 Testing the System

### Test Workflow 1: New Ticket Assignment

1. Create a new ticket as Admin
2. Assign to a Sub-Admin's department
3. Sub-Admin assigns to an Assignee
4. Assignee adds notes and closes ticket
5. Check dashboard for updated metrics

### Test Workflow 2: Email Integration

1. Configure email settings
2. Send POST request to `/api/webhooks/email`
3. Verify ticket creation
4. Check if it appears in dashboard

### Test Workflow 3: Performance Tracking

1. Create multiple tickets
2. Assign to different assignees
3. Close some tickets at different times
4. View Top Performers on dashboard
5. Verify efficiency scores

## 📚 Next Steps

1. **Implement Authentication**: Add login system
2. **Create More Views**: Build remaining CRUD pages
3. **Add Real-time Updates**: Implement SignalR
4. **Mobile Responsive**: Enhance mobile UI
5. **Report Generation**: Add PDF/Excel exports
6. **Email Templates**: Create professional email templates
7. **Customer Portal**: Build self-service portal

## 🆘 Support

For issues or questions:
1. Check this guide
2. Review README.md
3. Check application logs
4. Verify database integrity

## 📝 Environment Variables (Production)

Create `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-server;Database=crmdb;User Id=user;Password=pass;"
  },
  "Email": {
    "SmtpHost": "${EMAIL_SMTP_HOST}",
    "SmtpPort": "${EMAIL_SMTP_PORT}",
    "SmtpUser": "${EMAIL_SMTP_USER}",
    "SmtpPassword": "${EMAIL_SMTP_PASSWORD}"
  },
  "WhatsApp": {
    "ApiUrl": "${WHATSAPP_API_URL}",
    "ApiKey": "${WHATSAPP_API_KEY}"
  }
}
```

## 🚢 Deployment Options

### Docker Deployment
```bash
docker build -t crm-travel-agent .
docker run -p 8080:80 crm-travel-agent
```

### Azure Deployment
```bash
az webapp up --name crm-travel-agent --resource-group MyResourceGroup
```

### AWS Deployment
Use Elastic Beanstalk or ECS with the provided Dockerfile

---

**Ready to travel with confidence!** ✈️
