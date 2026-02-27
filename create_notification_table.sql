-- Создание таблицы Notification
CREATE TABLE IF NOT EXISTS "Notification"
(
    "Id"          UUID        NOT NULL PRIMARY KEY,
    "UserId"      UUID        NOT NULL REFERENCES "ToDoUser"("UserId"),
    "Type"        TEXT        NOT NULL,
    "Text"        TEXT        NOT NULL,
    "ScheduledAt" TIMESTAMPTZ NOT NULL,
    "IsNotified"  BOOLEAN     NOT NULL DEFAULT FALSE,
    "NotifiedAt"  TIMESTAMPTZ NULL
);

-- Индекс по UserId
CREATE INDEX IF NOT EXISTS "IX_Notification_UserId"
    ON "Notification" ("UserId");

-- Дополнительный индекс для быстрого поиска непрочитанных нотификаций
CREATE INDEX IF NOT EXISTS "IX_Notification_IsNotified_ScheduledAt"
    ON "Notification" ("IsNotified", "ScheduledAt");
