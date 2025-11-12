-- Script SQLite para criar a tabela Cotacao
-- Este script é opcional, pois o banco é criado automaticamente pela aplicação
-- Use este script apenas se quiser criar o banco manualmente com uma ferramenta SQLite

CREATE TABLE IF NOT EXISTS Cotacao (
    id INTEGER PRIMARY KEY,
    data TEXT NOT NULL,
    indexador TEXT NOT NULL,
    valor REAL NOT NULL
);

-- Inserir dados de exemplo (apenas se não existirem)
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (1, '2025-01-01', 'SQI', 10.50);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (2, '2025-01-02', 'SQI', 10.50);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (3, '2025-01-03', 'SQI', 10.50);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (6, '2025-01-06', 'SQI', 12.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (7, '2025-01-07', 'SQI', 12.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (8, '2025-01-08', 'SQI', 12.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (9, '2025-01-09', 'SQI', 12.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (10, '2025-01-10', 'SQI', 12.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (13, '2025-01-13', 'SQI', 12.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (14, '2025-01-14', 'SQI', 12.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (15, '2025-01-15', 'SQI', 12.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (16, '2025-01-16', 'SQI', 9.00);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (17, '2025-01-17', 'SQI', 9.00);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (20, '2025-01-20', 'SQI', 9.00);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (21, '2025-01-21', 'SQI', 7.75);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (22, '2025-01-22', 'SQI', 7.75);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (23, '2025-01-23', 'SQI', 7.75);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (24, '2025-01-24', 'SQI', 7.75);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (27, '2025-01-27', 'SQI', 8.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (28, '2025-01-28', 'SQI', 8.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (29, '2025-01-29', 'SQI', 8.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (30, '2025-01-30', 'SQI', 8.25);
INSERT OR IGNORE INTO Cotacao (id, data, indexador, valor) VALUES (31, '2025-01-31', 'SQI', 8.25);
