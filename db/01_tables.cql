-- SimpleStrategy com 1 réplica serve só para desenvolvimento local.
CREATE KEYSPACE IF NOT EXISTS encurtador
    WITH replication = {'class': 'SimpleStrategy', 'replication_factor': 1};

USE encurtador;

CREATE TABLE IF NOT EXISTS short_urls (
    short_code  text PRIMARY KEY,
    long_url    text,
    created_at  timestamp
);

-- Guarda o próximo ID livre, reservado pela API em blocos.
CREATE TABLE IF NOT EXISTS id_sequence (
    name     text PRIMARY KEY,
    next_id  bigint
);

-- Cria o contador uma única vez. IF NOT EXISTS evita que ele volte para 1.
INSERT INTO id_sequence (name, next_id)
VALUES ('short_url', 1)
IF NOT EXISTS;
