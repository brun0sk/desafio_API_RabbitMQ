CREATE DATABASE IF NOT EXISTS licitacoes_db;
USE licitacoes_db;

CREATE TABLE LICITACOES (
    id INT AUTO_INCREMENT PRIMARY KEY,
    dataHoraCadastro DATETIME NOT NULL,
    dataHoraAberturaProcesso DATETIME NOT NULL,
    codigoComprador int NOT NULL,
    dataHoraInicioPropostas DATETIME NOT NULL,
    dataHoraFimPropostas DATETIME NOT NULL,
    observacoes TEXT,
    resumo TEXT,
    numeroProcesso VARCHAR(255) NOT NULL
);