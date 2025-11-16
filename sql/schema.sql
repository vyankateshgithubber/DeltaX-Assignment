CREATE TABLE "Users" (
    "Id" SERIAL PRIMARY KEY,
    "Name" text NOT NULL,
    "Email" text NOT NULL
);

CREATE TABLE "Categories" (
    "Id" SERIAL PRIMARY KEY,
    "Name" text NOT NULL
);

CREATE TABLE "Tags" (
    "Id" SERIAL PRIMARY KEY,
    "Name" text NOT NULL
);

CREATE TABLE "FAQs" (
  "Id" SERIAL PRIMARY KEY,
  "Question" text NOT NULL,
  "Answer" text,
  "CategoryId" int NOT NULL REFERENCES "Categories"("Id"),
  "CreatedById" int NOT NULL REFERENCES "Users"("Id"),
  "UpdatedById" int REFERENCES "Users"("Id")
);

CREATE TABLE "FAQTags"(
    "FAQsId" int NOT NULL REFERENCES "FAQs"("Id"),
    "TagId" int NOT NULL REFERENCES "Tags"("Id"),
    PRIMARY KEY ("FAQsId", "TagId")
);