CREATE PROCEDURE [dbo].[ADD_CARTAO]
@nome VARCHAR(MAX), 
@dia_vencimento_fatura INT
AS
BEGIN

--	SELECT * FROM CARTAO

-- ADD_CARTAO  'nome_do_cartao',  28
 
INSERT INTO CARTAO (nome, dia_fechamento) SELECT @nome, @dia_vencimento_fatura
  
SELECT * FROM CARTAO
 
END