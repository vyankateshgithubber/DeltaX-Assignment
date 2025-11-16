INSERT INTO "Users" ("Name", "Email") VALUES
  ('Alice','alice@example.com'),
  ('Bob','bob@example.com');

INSERT INTO "Categories" ("Name") VALUES
  ('General'),
  ('Billing');

INSERT INTO "Tags" ("Name") VALUES 
    ('INVOICE'),
    ('REFUND');

INSERT INTO "FAQs" ("Question", "Answer", "CategoryId", "CreatedById", "UpdatedById") VALUES
  ('What is your return policy?','You can return items within 30 days of purchase.',1,1,NULL),
  ('How do I track my order?','You can track your order using the tracking number sent to your email.',1,2,NULL);

INSERT INTO "FAQTags" ("FAQsId", "TagId") VALUES
    (1,2),
    (2,1);

