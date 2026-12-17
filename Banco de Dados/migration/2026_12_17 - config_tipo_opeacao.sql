CREATE TABLE [dbo].[config_tipo_opeacao](
    id_config_tipo_opeacao INT NOT NULL IDENTITY(1,1),
    chave                  VARCHAR(100) NOT NULL,
    descricao              VARCHAR(200) NOT NULL,
    CONSTRAINT pk_config_tipo_opeacao PRIMARY KEY (id_config_tipo_opeacao),
    CONSTRAINT un_config_tipo_opeacao UNIQUE (chave)
)
GO

INSERT INTO [dbo].[config_tipo_opeacao] (chave, descricao)
VALUES
('CARTAO_DEBITO', 'Cartão de Débito'),
('CARTAO_CREDITO', 'Cartão de Crédito'),
('DEBITO_EM_CONTA', 'Débito em Conta'),
('TRANSFERENCIA', 'Transferência'),
('SAQUE', 'Saque'),
('DEPOSITO', 'Depósito'),
('PIX_SAIDA', 'Pix'),
('PIX_ENTRADA', 'Pix'),
('BOLETO', 'Boleto')
GO

-- Remove a constraint antiga (a lista fixa de valores)
ALTER TABLE [dbo].[conta_bancaria_movto] DROP CONSTRAINT [CK_conta_bancaria_movto_tipo_operacao]
GO

-- Cria a chave estrangeira para a tabela de configuração
ALTER TABLE [dbo].[conta_bancaria_movto] WITH CHECK
    ADD CONSTRAINT [FK_conta_bancaria_movto_config_tipo_opeacao]
    FOREIGN KEY ([tipo_opercao]) REFERENCES [dbo].[config_tipo_opeacao] ([chave])
GO

CREATE FUNCTION [dbo].[fn_descricao_tipo_opeacao] (@chave VARCHAR(100))
RETURNS VARCHAR(200)
AS
BEGIN
    RETURN (SELECT descricao
              FROM [dbo].[config_tipo_opeacao]
             WHERE chave = @chave)
END
GO