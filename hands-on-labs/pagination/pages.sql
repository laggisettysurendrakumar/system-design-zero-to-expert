CREATE TABLE holds (
    tenant TEXT NOT NULL,
    id INTEGER PRIMARY KEY,
    created_at INTEGER NOT NULL
);
CREATE INDEX holds_page ON holds(tenant, created_at DESC, id DESC);
INSERT INTO holds VALUES ('A',9,10), ('A',8,10), ('A',7,10), ('A',6,9), ('B',11,10);
