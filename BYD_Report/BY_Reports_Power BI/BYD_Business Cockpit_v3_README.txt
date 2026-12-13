================================================================================
LEIA-ME - Projeto BYD Business Cockpit v3 (formato aberto PBIP)
================================================================================

OBJETIVO
Atualizar o relatorio BYD_Business Cockpit para usar a fonte v3, preservando o
modelo de referencia (14 tabelas, 14 relacionamentos, 109 medidas) e religando
os 63 visuais restantes.

ARTEFATOS ENTREGUES
  BYD_Business Cockpit_v3.Report\   -> definicao do relatorio em JSON (paginas,
                                      visuais, temas, recursos estaticos). Pronto
                                      para ser usado como a camada .Report de um
                                      projeto .pbip. Nestle removido.
  _work_v3\new_measures.dax         -> 6 medidas novas (DAX)
  _work_v3\add_measures.cs          -> script Tabular Editor para as 6 medidas
  _work_v3\dMetas.dax               -> tabela calculada dMetas (5 metas)
  _work_v3\rebind_log.txt           -> 12 visuais removidos + 39 itens
  _work_v3\DOCUMENTACAO_COMPLETA.txt -> documentacao completa
  _work_v3\runbook.md               -> passo a passo

PASSOS (100% via Power BI Desktop / PBIP - sem zip binario)
  1. Abrir "BYD_Business Cockpit.pbix" (modelo de referencia) no Power BI Desktop.
  2. Arquivo > Salvar como > "BYD_Business Cockpit_v3.pbip"
     (isso cria BYD_Business Cockpit_v3.Report e .SemanticModel em texto puro).
  3. Fechar o Power BI Desktop.
  4. Substituir a pasta "BYD_Business Cockpit_v3.Report" gerada pelo Power BI
     pela pasta "BYD_Business Cockpit_v3.Report" entregue aqui (rebind aplicado,
     Nestle removido, 12 visuais sem base removidos).
  5. Abrir "BYD_Business Cockpit_v3.pbip" no Power BI Desktop.
     Verificacao: abre sem erro; visuais aparecem com alerta de campo ausente.
  6. Transformar dados: conferir se as consultas apontam para
     BYD_DataWarehouse_StarSchema_BI-v3.xlsx; se nao, alterar caminho e Atualizar.
  7. Adicionar as 6 medidas novas:
       Opcao A: Tabular Editor -> -L "BYD_Business Cockpit_v3" -S add_measures.cs -D
       Opcao B: colar de new_measures.dax na tabela @Medidas.
  8. Criar a tabela dMetas: colar dMetas.dax (Nova Tabela).
  9. Religar campos nos 63 visuais seguindo o Mapeamento (Secao 6 da
     DOCUMENTACAO_COMPLETA.txt) e excluir os 12 visuais do rebind_log.txt.
  10. Validar: visuais renderizam dados da v3, sem "Nao e possivel exibir o visual".
  11. (Opcional) Arquivo > Salvar como > .pbix para distribuir.

MAPPEAMENTO RESUMIDO (old -> new)
  dCalendario.Mes            -> dCalendario.Mes_Ano
  dCalendario.Nome_Mes       -> dCalendario.Mes_Nome
  dCalendario.Semana_ISO     -> dCalendario.Trimestre
  dCliente.Canal             -> dCanal.Canal_Venda
  dCliente.Nome_Cliente      -> dClientes.Nome_Cliente_Grupo
  dLocalidade.Regiao         -> dRegional.Regional_Comercial
  dLocalidade.Nome_Unidade   -> dRegional.Regional_Comercial
  dProduto.Categoria         -> dModelo.Categoria_Veiculo
  dProduto.Nome_Produto      -> dModelo.Modelo
  dProduto.SKU_ID            -> dModelo.ID_Modelo
  fDemanda_Forecast.Canal    -> dCanal.Canal_Venda
  Medidas.<nome>             -> @Medidas.<nome mapeado> (ver Secao 6)

MEDIDAS NOVAS (6)
  Share Volume Clientes %, Concentracao Top-3 %, Contas Ativas,
  Pareto Clientes %, Ocupacao Planta Mais Ocupada %, Delta Receita Produto R$.

OBSERVACOES DE DADOS
  - Fato_Producao_Industrial: apenas PLT01/PLT02/PLT03.
  - Fato_MarketShare_Concorrencia: apenas Out/25 e Out/26.
  - Fato_Global_BYD: mistura mensal/trimestral/anual (medidas filtram por
    Tipo_Registro).
  - dMetas nao existe na v3 (criar via DAX).

Nenhum arquivo .pbix foi gerado ou empacotado via zipfile nesta etapa.
================================================================================
FIM
================================================================================