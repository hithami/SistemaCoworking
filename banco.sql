-- tabela sala 
CREATE TABLE sala (  
    id_sala SERIAL PRIMARY KEY,
    nome VARCHAR(50) NOT NULL UNIQUE 
); 
-- tabela agendamento
CREATE TABLE agendamento (
    id_agendamento SERIAL PRIMARY KEY,
    data_hora_inicio TIMESTAMP NOT NULL,
    data_hora_fim TIMESTAMP NOT NULL,
    id_sala INTEGER NOT NULL,
    CONSTRAINT fk_sala FOREIGN KEY (id_sala)
        REFERENCES sala(id_sala) 
        ON DELETE CASCADE, -- chave estrangeira tabela sala (fk)
    CONSTRAINT check_datas_agendamento CHECK (data_hora_fim > data_hora_inicio) -- data do fim nao pode ser maior que data do inicio
);
-- tabela log operacao
CREATE TABLE log_operacao (
    id_log SERIAL PRIMARY KEY,
    nome_tabela VARCHAR(50) NOT NULL,
    tipo_operacao VARCHAR(50) NOT NULL,
    data_hora_operacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP -- define data e hora automatico no momento da insercao
);

-- funcao log_operacao
CREATE OR REPLACE FUNCTION funcao_log()
RETURNS TRIGGER AS $$
BEGIN -- inicio bloco comandos funcao 
    INSERT INTO log_operacao (nome_tabela, tipo_operacao)
    VALUES (TG_TABLE_NAME, TG_OP);

    IF (TG_OP = 'DELETE') THEN -- se a operação foi um DELETE, retorna o registro antigo 'OLD'
        RETURN OLD;
    END IF;

    RETURN NEW; -- se não foi DELETE foi 'INSERT ou UPDATE'
END;
$$ LANGUAGE plpgsql; 

-- trigger sala log
CREATE TRIGGER trigger_sala 
AFTER INSERT OR UPDATE OR DELETE ON sala 
FOR EACH ROW 
EXECUTE FUNCTION funcao_log();

--trigger agendamento log
CREATE TRIGGER trigger_agendamento 
AFTER INSERT OR UPDATE OR DELETE ON agendamento 
FOR EACH ROW 
EXECUTE FUNCTION funcao_log();

--funcao horario agendamento
CREATE OR REPLACE FUNCTION funcao_horario()
RETURNS TRIGGER AS $$
BEGIN 
    IF EXISTS (
        SELECT 1 FROM agendamento
        WHERE id_sala = NEW.id_sala
        AND (NEW.id_agendamento IS NULL OR id_agendamento <> NEW.id_agendamento)
        AND(
            NEW.data_hora_inicio < data_hora_fim -- meu novo agendamento começa ANTES do agendamento antigo terminar?
            AND
            NEW.data_hora_fim > data_hora_inicio -- meu novo agendamento termina DEPOIS do agendamento antigo começar?
        )
    ) THEN
        RAISE EXCEPTION 'Esta sala já está ocupada nesse horário! Agende outro horário :)';
    END IF;
    RETURN NEW; -- se n der erro salva o agendamento
END;
$$ LANGUAGE plpgsql;

--trigger agendamento conflito de horario
CREATE TRIGGER valida_horario
BEFORE INSERT OR UPDATE ON agendamento -- disparar sensor antes da informacao ser salva para validar
FOR EACH ROW 
EXECUTE FUNCTION funcao_horario(); 

--função não permitir deletar sala cm agendamento futuro
CREATE OR REPLACE FUNCTION funcao_block_exclusao()
RETURNS TRIGGER AS $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM agendamento
        WHERE id_sala = OLD.id_sala 
        AND data_hora_inicio > NOW()
    ) THEN
        RAISE EXCEPTION 'Esta sala não pode ser deletada pois possui um agendamento futuro!';
    END IF;
    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

-- trigger n permitir deletar sala com agedamento futuro
CREATE TRIGGER trigger_block_delete
BEFORE DELETE ON sala 
FOR EACH ROW 
EXECUTE FUNCTION funcao_block_exclusao();

