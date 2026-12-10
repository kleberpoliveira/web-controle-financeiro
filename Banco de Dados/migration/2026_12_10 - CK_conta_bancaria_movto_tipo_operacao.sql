ALTER TABLE [dbo].[conta_bancaria_movto] DROP CONSTRAINT [CK_conta_bancaria_movto_tipo_operacao]
GO

ALTER TABLE [dbo].[conta_bancaria_movto]  WITH CHECK ADD  CONSTRAINT [CK_conta_bancaria_movto_tipo_operacao] CHECK  ((
[tipo_opercao]='CARTAO_DEBITO' OR 
[tipo_opercao]='DEBITO_EM_CONTA' OR 
[tipo_opercao]='TRANSFERENCIA' OR 
[tipo_opercao]='SAQUE' OR 
[tipo_opercao]='DEPOSITO' OR 
[tipo_opercao]='PIX_SAIDA' OR 
[tipo_opercao]='PIX_ENTRADA' OR 
[tipo_opercao]='BOLETO'

))
GO

ALTER TABLE [dbo].[conta_bancaria_movto] CHECK CONSTRAINT [CK_conta_bancaria_movto_tipo_operacao]
GO


