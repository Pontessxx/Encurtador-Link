-- SimpleStrategy com 1 réplica serve só para desenvolvimento local.
CREATE KEYSPACE IF NOT EXISTS encurtador
    WITH replication = {'class': 'SimpleStrategy', 'replication_factor': 1};

USE encurtador;

CREATE TABLE IF NOT EXISTS short_urls (
    short_code  text PRIMARY KEY,
    long_url    text,
    is_custom   boolean,
    created_at  timestamp
);
