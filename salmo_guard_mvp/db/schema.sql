-- PostgreSQL schema for SalmoGuard MVP

CREATE TABLE "Users" (
  "Id" serial PRIMARY KEY,
  "Name" varchar(200) NOT NULL,
  "Email" varchar(200) NOT NULL UNIQUE,
  "PasswordHash" varchar(500) NOT NULL,
  "CreatedAt" timestamptz DEFAULT now()
);

CREATE TABLE "Images" (
  "Id" serial PRIMARY KEY,
  "UserId" int REFERENCES "Users"("Id") ON DELETE CASCADE,
  "ImageUrl" text NOT NULL,
  "UploadedAt" timestamptz DEFAULT now()
);

CREATE TABLE "Predictions" (
  "Id" serial PRIMARY KEY,
  "ImageId" int REFERENCES "Images"("Id") ON DELETE CASCADE,
  "PredictionResult" varchar(200),
  "Confidence" numeric,
  "Recommendation" text,
  "CreatedAt" timestamptz DEFAULT now()
);

CREATE TABLE "Alerts" (
  "Id" serial PRIMARY KEY,
  "PredictionId" int REFERENCES "Predictions"("Id") ON DELETE CASCADE,
  "AlertType" varchar(100),
  "Status" varchar(50) DEFAULT 'New',
  "CreatedAt" timestamptz DEFAULT now()
);
