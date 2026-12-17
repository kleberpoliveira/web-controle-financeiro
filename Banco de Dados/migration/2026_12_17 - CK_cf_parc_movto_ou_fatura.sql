ALTER TABLE [dbo].[cf_parc] WITH CHECK
    ADD CONSTRAINT [CK_cf_parc_movto_ou_fatura]
    CHECK (id_conta_bancaria_movto IS NULL OR id_fatura IS NULL)
GO