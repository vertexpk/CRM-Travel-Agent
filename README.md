# CRM Travel Agent - Comprehensive Ticketing System

A feature-rich Customer Relationship Management (CRM) system designed for travel agencies with integrated messaging, intelligent ticket management, hierarchical user roles, and advanced analytics.

## 🌟 Key Features

### 1. Messaging Integration & Automatic Ticket Generation

- **WhatsApp Integration**: Automatically receives WhatsApp messages and converts them into tickets
- **Email Integration**: Processes incoming emails and creates tickets automatically
- **Automatic Ticket Creation**: Each message triggers ticket creation with:
  - Unique ticket number (e.g., TKT-20251207143020-5432)
  - Extracted sender information (name, email, phone)
  - Message content and timestamp
  - Auto-assigned priority based on keywords
  - Automatic department routing (configurable)

### 2. Ticket Management System

#### Ticket Status Workflow
- **Active**: Newly created or currently being worked on
- **Pending**: Waiting for action or response
- **Closed**: Resolved or completed

#### Ticket Features
- SLA tracking with deadlines
- Priority levels (Low, Medium, High, Urgent)
- Department assignment
- Assignee tracking
- Complete ticket history
- Internal and public notes
- First response time tracking

### 3. User Hierarchy & Role-Based Access

#### Role Structure
```
Admin
├── Can create Sub-Admins and Assignees
├── Full system access
├── Can assign tickets across all departments
└── Access to all reports and analytics

Sub-Admin
├── Created by Admin
├── Assigned to specific department
├── Can create Assignees in their department
├── Cannot create other Sub-Admins
├── Can assign tickets within their department
└── Access to department-specific analytics

Assignee
├── Created by Admin or Sub-Admin
├── Assigned to specific department
├── Can work on and close tickets
├── Cannot reassign tickets
└── Limited to assigned tickets view
```

#### Assignment Rules
- Only Admin and Sub-Admins can assign tickets
- Assignees can only work on tickets assigned to them
- Clear accountability chain for every ticket

### 4. Dashboard & Analytics

#### Overview Metrics
- Total tickets (all-time and filtered by date range)
- Active, Pending, and Closed ticket counts
- Average resolution time
- Tickets due today
- Overdue tickets count

#### Performance Analysis
- **Top Performers List**: Ranked by efficiency score
  - Tickets closed
  - Average resolution time
  - Efficiency score calculation
  - Performance trends

#### Department Insights
- Ticket distribution across departments
- Department-wise resolution times
- Assignee count per department
- Bottleneck identification
- Active vs. closed ticket ratios

#### Ticket Trends
- Daily ticket creation trends
- Resolution rate over time
- Pending ticket accumulation

### 5. Chatbot Integration

#### Knowledge Base Management
- Create and manage FAQ responses
- Department-specific knowledge base
- Category organization
- Auto-suggest responses based on ticket content
- Simple keyword matching (extensible to ML-based)

#### Use Cases
- Quick responses to common questions
- Suggested replies for assignees
- Automated initial responses
- Standard operating procedures

### 6. Notification System

#### Notification Types
- New ticket created
- Ticket assigned
- Status changed
- Ticket closed
- SLA warnings
- Internal notes added

#### Notification Channels
- In-app notifications
- Email notifications (configurable)
- WhatsApp notifications (configurable)

### 7. Additional Features

#### SLA Tracking
- Configurable SLA deadlines
- Response time tracking
- Resolution time monitoring
- SLA breach alerts

#### Internal Notes
- Private notes visible only to Admin/Sub-Admin
- Collaboration between management
- Audit trail maintenance

#### Report Export
- Performance metrics export
- Custom date range filtering
- Department-wise reports
- User performance reports
- Multi-level filters

## 🏗️ Architecture

### Technology Stack
- **Backend**: ASP.NET Core 9.0 MVC
- **Database**: SQLite (Entity Framework Core)
- **Frontend**: Razor Views with Bootstrap 5
- **API**: RESTful endpoints for webhooks

### Database Schema

#### Core Models
1. **User**: Admin, SubAdmin, Assignee roles
2. **Department**: Organizational units
3. **Ticket**: Main ticket entity
4. **TicketNote**: Comments and notes
5. **TicketHistory**: Audit trail
6. **Notification**: User notifications
7. **ChatbotKnowledgeBase**: FAQ/responses

### Service Layer

#### Services
- `UserService`: User management and hierarchy
- `DepartmentService`: Department operations
- `TicketService`: Ticket lifecycle management
- `MessagingService`: Message processing
- `EmailService`: Email integration
- `WhatsAppService`: WhatsApp integration
- `ChatbotService`: Automated responses
- `DashboardService`: Analytics and metrics
- `NotificationService`: Notification management

## 🚀 Getting Started

### Prerequisites
- .NET 9.0 SDK
- Visual Studio 2022 or VS Code
- SQLite

### Installation

1. **Clone the repository**
   ```bash
   cd "/workspaces/CodeUpdates/CRM Travel Agent"
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Configure email settings** (appsettings.json)
   ```json
   "Email": {
     "SmtpHost": "smtp.gmail.com",
     "SmtpPort": "587",
     "SmtpUser": "your-email@gmail.com",
     "SmtpPassword": "your-app-password",
     "FromEmail": "your-email@gmail.com"
   }
   ```

4. **Configure WhatsApp settings** (appsettings.json)
   ```json
   "WhatsApp": {
     "ApiUrl": "https://api.whatsapp.com/send",
     "ApiKey": "your-api-key",
     "PhoneNumberId": "your-phone-number-id"
   }
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the application**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`

### Database Initialization

The database is automatically created on first run with the schema defined in `ApplicationDbContext`. To seed initial data, you can add a seeder service.

## 📡 API Endpoints

### Webhook Endpoints

#### WhatsApp Webhook
```
POST /api/webhooks/whatsapp
Content-Type: application/json

{
  // WhatsApp webhook payload
}
```

#### Email Webhook
```
POST /api/webhooks/email
Content-Type: application/json

{
  "from": "sender@example.com",
  "subject": "Email subject",
  "body": "Email content"
}
```

### Dashboard API

#### Get Metrics
```
GET /Dashboard/GetMetrics?departmentId=1
```

#### Top Performers
```
GET /Dashboard/TopPerformers?departmentId=1
```

#### Department Statistics
```
GET /Dashboard/DepartmentStats
```

## 📊 Usage Examples

### Creating a Ticket Manually
1. Navigate to Tickets → Create
2. Fill in sender details
3. Enter subject and content
4. Select department and priority
5. Click Create

### Assigning a Ticket
1. Open ticket details
2. Click "Assign" button
3. Select assignee from dropdown
4. Confirm assignment

### Adding Internal Notes
1. Open ticket details
2. Add note content
3. Check "Internal Note" checkbox
4. Submit

### Viewing Performance Metrics
1. Navigate to Dashboard
2. View Top Performers section
3. Filter by department if needed
4. Export reports as needed

## 🔐 Security Considerations

### Recommendations for Production

1. **Implement Authentication**
   - Add ASP.NET Core Identity
   - Use JWT tokens for API
   - Implement password hashing (BCrypt)

2. **Secure Webhook Endpoints**
   - Add webhook signature verification
   - Implement rate limiting
   - Use HTTPS only

3. **Data Protection**
   - Encrypt sensitive data
   - Use Azure Key Vault or similar for secrets
   - Implement data retention policies

4. **Authorization**
   - Enforce role-based access control
   - Validate permissions on every action
   - Audit log all administrative actions

## 🛠️ Configuration

### Email Setup (Gmail Example)

1. Enable 2-factor authentication on your Gmail account
2. Generate an App Password
3. Update `appsettings.json` with credentials

### WhatsApp Business API Setup

1. Register for WhatsApp Business API
2. Get API credentials
3. Configure webhook URL
4. Update `appsettings.json`

## 📈 Performance Optimization

### Database Optimization
- Indexes on frequently queried fields (TicketNumber, Email, Status)
- Eager loading with Include() for related entities
- Query filtering at database level

### Caching Strategy
- Cache department lists
- Cache knowledge base
- Session-based user data caching

## 🧪 Testing

### Unit Testing (To Implement)
- Service layer tests
- Repository pattern tests
- Business logic validation

### Integration Testing
- Webhook endpoint testing
- Email/WhatsApp integration tests
- End-to-end workflow tests

## 📝 Customization

### Adding New Ticket Sources
1. Create a new service implementing message processing
2. Add webhook endpoint in `WebhooksController`
3. Register service in `Program.cs`

### Custom Department Routing Rules
Modify `MessagingService.DetermineDepartmentAsync()` to implement:
- Keyword-based routing
- Email domain routing
- Time-based routing
- ML-based classification

### Enhanced Chatbot
Integrate with:
- OpenAI GPT for intelligent responses
- Azure Bot Service
- DialogFlow
- Custom NLP models

## 🤝 Contributing

This is a comprehensive CRM system that can be extended with:
- Multi-language support
- Advanced reporting with charts
- Mobile app integration
- Customer portal
- Integration with travel booking systems
- Advanced SLA management
- Team collaboration features

## 📄 License

This project is provided as-is for educational and commercial use.

## 🆘 Support

For issues and questions:
1. Check the documentation
2. Review existing tickets
3. Create a new issue with detailed description

## 🎯 Roadmap

### Phase 1 (Current)
- ✅ Core ticket management
- ✅ User hierarchy
- ✅ Basic analytics
- ✅ Messaging integration framework

### Phase 2 (Planned)
- [ ] Authentication & Authorization
- [ ] Advanced reporting with charts
- [ ] Real-time notifications (SignalR)
- [ ] Customer self-service portal

### Phase 3 (Future)
- [ ] Mobile application
- [ ] AI-powered chatbot
- [ ] Advanced workflow automation
- [ ] Integration with popular travel APIs

## 🏆 Best Practices Implemented

1. **Separation of Concerns**: Controllers, Services, Models
2. **Dependency Injection**: All services are injected
3. **Repository Pattern**: DbContext abstraction
4. **Clean Code**: Well-documented and structured
5. **Scalability**: Service-based architecture
6. **Maintainability**: Modular design

---

**Built with ❤️ for Travel Agencies**
