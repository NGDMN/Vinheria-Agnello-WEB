-- =============================================
-- Vinheria Agnello - DCL do modulo de estoque em C# (Azure SQL / T-SQL)
-- Executar conectado ao BANCO da Vinheria (nao ao master), como administrador.
-- Usuario separado do vinheria_app (site em Java), cada um com o minimo que precisa.
-- =============================================

CREATE USER vinheria_estoque WITH PASSWORD = '<SENHA_FORTE>';

-- Estoque: ler, cadastrar e alterar vinhos (inclusive ativo = 0, a exclusao logica)
GRANT SELECT, INSERT, UPDATE ON dbo.TB_Vinho TO vinheria_estoque;

-- Apenas leitura dos tipos, para preencher o campo "Tipo" do formulario
GRANT SELECT ON dbo.TB_Tipo_Vinho TO vinheria_estoque;

-- Propositalmente SEM:
--   DELETE em TB_Vinho (a exclusao do modulo e logica: UPDATE ... SET ativo = 0)
--   qualquer acesso a TB_Usuario

-- Conferencia: lista as permissoes concedidas ao usuario
SELECT OBJECT_NAME(major_id) AS tabela, permission_name, state_desc
FROM sys.database_permissions
WHERE grantee_principal_id = USER_ID('vinheria_estoque')
  AND class = 1
ORDER BY tabela, permission_name;
