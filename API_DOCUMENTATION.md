# CRM Travel Agent - API Documentation

## Overview

This document describes the API endpoints available in the CRM Travel Agent system for webhook integrations and programmatic access.

## Base URL

```
Development: https://localhost:5001
Production: https://your-domain.com
```

## Authentication

🔐 **Note**: Currently, the API does not implement authentication. For production use, implement:
- JWT Bearer tokens
- API Keys
- OAuth 2.0

## Webhook Endpoints

### 1. WhatsApp Webhook

Receive incoming WhatsApp messages and automatically create tickets.

**Endpoint:** `POST /api/webhooks/whatsapp`

**Headers:**
```
Content-Type: application/json
```

**Request Body:**
```json
{
  "object": "whatsapp_business_account",
  "entry": [{
    "id": "WHATSAPP_BUSINESS_ACCOUNT_ID",
    "changes": [{
      "value": {
        "messaging_product": "whatsapp",
        "metadata": {
          "display_phone_number": "PHONE_NUMBER",
          "phone_number_id": "PHONE_NUMBER_ID"
        },
        "contacts": [{
          "profile": {
            "name": "Customer Name"
          },
          "wa_id": "WHATSAPP_ID"
        }],
        "messages": [{
          "from": "SENDER_PHONE",
          "id": "MESSAGE_ID",
          "timestamp": "TIMESTAMP",
          "text": {
            "body": "Message content"
          },
          "type": "text"
        }]
      },
      "field": "messages"
    }]
  }]
}
```

**Response:**
```json
{
  "status": "success",
  "message": "Webhook processed successfully"
}
```

**Status Codes:**
- `200 OK`: Webhook processed successfully
- `400 Bad Request`: Invalid webhook data
- `500 Internal Server Error`: Processing error

---

### 2. Email Webhook

Receive incoming emails and automatically create tickets.

**Endpoint:** `POST /api/webhooks/email`

**Headers:**
```
Content-Type: application/json
```

**Request Body:**
```json
{
  "from": "customer@example.com",
  "subject": "Flight booking inquiry",
  "body": "I would like to book a flight from New York to London."
}
```

**Response:**
```json
{
  "status": "success",
  "ticketNumber": "TKT-20251207143020-5432",
  "ticketId": 123
}
```

**Status Codes:**
- `200 OK`: Email processed and ticket created
- `400 Bad Request`: Missing required fields
- `500 Internal Server Error`: Processing error

---

## Dashboard API Endpoints

### 3. Get Dashboard Metrics

Retrieve comprehensive dashboard metrics and statistics.

**Endpoint:** `GET /Dashboard/GetMetrics`

**Query Parameters:**
- `departmentId` (optional): Filter by department ID
- `startDate` (optional): Start date for filtering (ISO 8601 format)
- `endDate` (optional): End date for filtering (ISO 8601 format)

**Example Request:**
```
GET /Dashboard/GetMetrics?departmentId=1&startDate=2025-12-01&endDate=2025-12-07
```

**Response:**
```json
{
  "totalTickets": 150,
  "activeTickets": 45,
  "pendingTickets": 20,
  "closedTickets": 85,
  "averageResolutionTimeHours": 12.5,
  "ticketsDueToday": 8,
  "overdueTickets": 3,
  "topPerformers": [
    {
      "userId": 5,
      "userName": "John Smith",
      "department": "Sales",
      "ticketsClosed": 25,
      "ticketsActive": 5,
      "averageResolutionTimeHours": 8.5,
      "efficiencyScore": 294.12
    }
  ],
  "departmentStatistics": [
    {
      "departmentId": 1,
      "departmentName": "Sales",
      "totalTickets": 60,
      "activeTickets": 15,
      "pendingTickets": 8,
      "closedTickets": 37,
      "assigneeCount": 4,
      "averageResolutionTimeHours": 10.2
    }
  ],
  "ticketTrends": [
    {
      "date": "2025-12-01T00:00:00Z",
      "created": 12,
      "closed": 8,
      "pending": 4
    }
  ]
}
```

---

### 4. Get Top Performers

Retrieve ranked list of top-performing assignees.

**Endpoint:** `GET /Dashboard/TopPerformers`

**Query Parameters:**
- `departmentId` (optional): Filter by department
- `count` (optional): Number of performers to return (default: 10)

**Example Request:**
```
GET /Dashboard/TopPerformers?departmentId=1&count=5
```

**Response:**
```json
[
  {
    "userId": 5,
    "userName": "John Smith",
    "department": "Sales",
    "ticketsClosed": 25,
    "ticketsActive": 5,
    "averageResolutionTimeHours": 8.5,
    "efficiencyScore": 294.12
  },
  {
    "userId": 6,
    "userName": "Sarah Johnson",
    "department": "Sales",
    "ticketsClosed": 22,
    "ticketsActive": 3,
    "averageResolutionTimeHours": 9.2,
    "efficiencyScore": 239.13
  }
]
```

---

### 5. Get Department Statistics

Retrieve performance statistics for all departments.

**Endpoint:** `GET /Dashboard/DepartmentStats`

**Example Request:**
```
GET /Dashboard/DepartmentStats
```

**Response:**
```json
[
  {
    "departmentId": 1,
    "departmentName": "Sales",
    "totalTickets": 60,
    "activeTickets": 15,
    "pendingTickets": 8,
    "closedTickets": 37,
    "assigneeCount": 4,
    "averageResolutionTimeHours": 10.2
  },
  {
    "departmentId": 2,
    "departmentName": "Support",
    "totalTickets": 45,
    "activeTickets": 12,
    "pendingTickets": 5,
    "closedTickets": 28,
    "assigneeCount": 3,
    "averageResolutionTimeHours": 14.8
  }
]
```

---

### 6. Get Overdue Tickets

Retrieve all tickets that have exceeded their SLA deadline.

**Endpoint:** `GET /Dashboard/OverdueTickets`

**Example Request:**
```
GET /Dashboard/OverdueTickets
```

**Response:**
```json
[
  {
    "id": 123,
    "ticketNumber": "TKT-20251205140000-1234",
    "subject": "Urgent booking issue",
    "status": "Active",
    "priority": 4,
    "slaDeadline": "2025-12-06T14:00:00Z",
    "createdAt": "2025-12-05T14:00:00Z",
    "assignedTo": {
      "id": 5,
      "name": "John Smith"
    },
    "department": {
      "id": 1,
      "name": "Sales"
    }
  }
]
```

---

## Chatbot Endpoints

### 7. Get Suggested Response

Get AI/knowledge-base suggested response for a query.

**Endpoint:** `POST /Tickets/GetSuggestedResponse`

**Request Body:**
```json
{
  "query": "How do I change my flight booking?",
  "departmentId": 1
}
```

**Response:**
```json
{
  "response": "To change your flight booking, please provide your booking reference number and the new preferred dates. Our team will check availability and process the change. Note that change fees may apply."
}
```

---

## Integration Examples

### SendGrid Email Webhook Integration

Configure SendGrid to forward emails to your webhook:

**SendGrid Inbound Parse Setup:**
1. Go to Settings → Inbound Parse
2. Add your domain
3. Set destination URL: `https://your-domain.com/api/webhooks/email`

**SendGrid Payload Transformation:**
```javascript
// Azure Function or middleware to transform SendGrid payload
module.exports = async function (context, req) {
    const sendgridPayload = req.body;
    
    const transformedPayload = {
        from: sendgridPayload.from,
        subject: sendgridPayload.subject,
        body: sendgridPayload.text || sendgridPayload.html
    };
    
    // Forward to CRM webhook
    await fetch('https://your-crm.com/api/webhooks/email', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(transformedPayload)
    });
};
```

---

### Twilio WhatsApp Integration

**Twilio Webhook Configuration:**
1. Configure your Twilio WhatsApp number
2. Set webhook URL: `https://your-domain.com/api/webhooks/whatsapp`

**Twilio to CRM Transformation:**
```javascript
// Express.js middleware example
app.post('/twilio-whatsapp', async (req, res) => {
    const twilioPayload = req.body;
    
    const crmPayload = {
        // Transform Twilio format to your CRM format
        object: "whatsapp_business_account",
        entry: [{
            changes: [{
                value: {
                    contacts: [{
                        profile: { name: twilioPayload.ProfileName },
                        wa_id: twilioPayload.WaId
                    }],
                    messages: [{
                        from: twilioPayload.From.replace('whatsapp:', ''),
                        text: { body: twilioPayload.Body },
                        timestamp: new Date().toISOString()
                    }]
                }
            }]
        }]
    };
    
    await fetch('https://your-crm.com/api/webhooks/whatsapp', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(crmPayload)
    });
    
    res.status(200).send('OK');
});
```

---

## Error Responses

All endpoints return errors in the following format:

```json
{
  "error": "Error message description",
  "code": "ERROR_CODE",
  "details": {
    // Additional error details
  }
}
```

**Common Error Codes:**
- `400`: Bad Request - Invalid input
- `401`: Unauthorized - Missing authentication
- `403`: Forbidden - Insufficient permissions
- `404`: Not Found - Resource not found
- `500`: Internal Server Error - Server-side error

---

## Rate Limiting

**Recommendations for Production:**

```csharp
// Add to Program.cs
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 100,
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(1)
            }));
});
```

**Limits:**
- Webhook endpoints: 100 requests/minute per IP
- Dashboard API: 1000 requests/minute per user
- Chatbot API: 50 requests/minute per session

---

## Webhook Security

### Verifying Webhook Signatures

**WhatsApp Business Platform:**
```csharp
public bool VerifyWhatsAppSignature(string payload, string signature)
{
    var secret = _configuration["WhatsApp:WebhookSecret"];
    using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
    var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
    var computedSignature = "sha256=" + BitConverter.ToString(hash).Replace("-", "").ToLower();
    return signature == computedSignature;
}
```

**SendGrid:**
```csharp
public bool VerifySendGridSignature(string payload, string signature, string timestamp)
{
    var publicKey = _configuration["SendGrid:PublicKey"];
    // Use SendGrid's verification library
    return EventWebhook.VerifySignature(publicKey, payload, signature, timestamp);
}
```

---

## Testing Webhooks

### Using cURL

**Test Email Webhook:**
```bash
curl -X POST https://localhost:5001/api/webhooks/email \
  -H "Content-Type: application/json" \
  -d '{
    "from": "test@example.com",
    "subject": "Test Ticket",
    "body": "This is a test message"
  }'
```

**Test WhatsApp Webhook:**
```bash
curl -X POST https://localhost:5001/api/webhooks/whatsapp \
  -H "Content-Type: application/json" \
  -d '{
    "object": "whatsapp_business_account",
    "entry": [{"changes": [{"value": {"messages": [{"from": "1234567890", "text": {"body": "Test"}}]}}]}]
  }'
```

### Using Postman

1. Import collection from `/docs/postman-collection.json` (TODO)
2. Set environment variables
3. Run tests

---

## Webhook Retry Logic

**Recommended Implementation:**

```csharp
public async Task<bool> ProcessWithRetry(Func<Task> action, int maxRetries = 3)
{
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            await action();
            return true;
        }
        catch (Exception ex)
        {
            if (i == maxRetries - 1) throw;
            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, i))); // Exponential backoff
        }
    }
    return false;
}
```

---

## Monitoring & Logging

**Application Insights Integration:**

```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

**Custom Logging:**

```csharp
_logger.LogInformation("Webhook received from {Source} for {Email}", 
    ticket.Source, ticket.SenderEmail);
```

---

**For more information, see the main [README.md](README.md)**
