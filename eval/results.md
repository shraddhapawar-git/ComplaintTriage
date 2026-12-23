# Accuracy results (2026-12-23)

- Cases: 20
- Category accuracy: 20/20 (100%)
- Urgency accuracy: 19/20 (95%)
- Sent to human review (validation failed): 0

| # | Subject | Expected | Got | Category | Urgency |
|---|---------|----------|-----|----------|---------|
| 1 | Charged twice | Billing/High | Billing/High | ok | ok |
| 2 | Wrong tax on invoice | Billing/Medium | Billing/Medium | ok | ok |
| 3 | Copy of invoice | Billing/Low | Billing/Low | ok | ok |
| 4 | Refund still pending | Billing/Medium | Billing/High | ok | miss |
| 5 | Medicine not delivered | Delivery/High | Delivery/High | ok | ok |
| 6 | Marked delivered, not received | Delivery/Medium | Delivery/Medium | ok | ok |
| 7 | Slightly late parcel | Delivery/Low | Delivery/Low | ok | ok |
| 8 | Kettle sparked | Product Quality/High | Product Quality/High | ok | ok |
| 9 | Backpack zip broke | Product Quality/Medium | Product Quality/Medium | ok | ok |
| 10 | Cushion colour | Product Quality/Low | Product Quality/Low | ok | ok |
| 11 | Missed installation again | Service/High | Service/High | ok | ok |
| 12 | Rude support agent | Service/Medium | Service/Medium | ok | ok |
| 13 | Long chat wait | Service/Low | Service/Low | ok | ok |
| 14 | App crashes at payment | Technical Issue/High | Technical Issue/High | ok | ok |
| 15 | No notifications | Technical Issue/Medium | Technical Issue/Medium | ok | ok |
| 16 | Dark mode resets | Technical Issue/Low | Technical Issue/Low | ok | ok |
| 17 | Account hijacked | Account Access/High | Account Access/High | ok | ok |
| 18 | OTP not arriving | Account Access/Medium | Account Access/Medium | ok | ok |
| 19 | Store in Pune? | Other/Low | Other/Low | ok | ok |
| 20 | Quick note | Other/Low | Other/Low | ok | ok |
