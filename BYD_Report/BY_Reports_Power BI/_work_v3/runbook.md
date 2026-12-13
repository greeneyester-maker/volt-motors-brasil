# Runbook — Atualização do BYD Business Cockpit para v3

## ATENCAO - ABORDAGEM SEGURA (RECOMENDADA)
Nao use o arquivo gerado por zip-surgery (BYD_Business Cockpit_v3.pbix) se ele
nao abrir. O caminho nativo e seguro do Power BI e:
  a) Usar o formato PBIP (Arquivo > Salvar como > *.pbip) nos dois relatorios,
     o que expoe .Report e .SemanticModel em JSON/TMDL editaveis, OU
  b) Copiar/colar os visuais entre duas janelas do Power BI Desktop:
     - Abrir BYD_Business Cockpit.pbix (modelo valido) em uma janela.
     - Abrir BYD_Business Cockpit_Final.pbix em outra janela.
     - Em cada pagina do Final: Ctrl+A, Ctrl+C; na janela do modelo: Ctrl+V.
     - Salvar como BYD_Business Cockpit_v3.pbix.
  Os visuais aparecerao com alerta de campo ausente (esperado antes do mapeamento),
  mas o arquivo salva e reabre sem corromper.
  Em seguida aplicar o Mapeamento (Secao 6) nos 63 visuais e excluir os 12 listados
  em rebind_log.txt.

## Arquivo gerado (experimental, via zip-surgery)
`C:\Users\Note HP\Desktop\Cabral\BYD\BYD_Report\BY_Reports_Power BI\BYD_Business Cockpit_v3.pbix`
- Modelo: copiado do `BYD_Business Cockpit.pbix` (estrutura de referência) — 14 tabelas, 14 relacionamentos, 109 medidas, dMetas.
- Relatório: 6 páginas / 63 visuais religados para a nomenclatura v3 (12 visuais sem base factual foram removidos).
- Backup completo em `...\_backup_2026-11-27\`.

## Passo 1 — Abrir e verificar a fonte (Power BI Desktop)
1. Abrir `BYD_Business Cockpit_v3.pbix`.
2. **Transformar dados** → conferir se as consultas apontam para `BYD_DataWarehouse_StarSchema_BI-v3.xlsx`.
   - Se apontar para outro arquivo: **Fonte de dados** → alterar caminho para `C:\Users\Note HP\Desktop\Cabral\BYD\BYD_Bases\BYD_DataWarehouse_StarSchema_BI-v3.xlsx` e aplicar.
3. **Atualizar** (Refresh) e confirmar que todas as 14 tabelas carregam sem erro.

## Passo 2 — Adicionar as 6 medidas novas (escolha uma opção)
**Opção A — Tabular Editor (1 comando, após abrir o PBIX):**
```
"C:\Program Files (x86)\Tabular Editor\TabularEditor.exe" -L "BYD_Business Cockpit_v3" -S "C:\Users\Note HP\AppData\Local\Temp\opencode\add_measures.cs" -D
```
Depois salve o PBIX no Power BI Desktop.

**Opção B — manual:** colar as 6 medidas de `C:\Users\Note HP\AppData\Local\Temp\opencode\new_measures.dax` na tabela `@Medidas`.

## Passo 3 — Validação visual (por página)
- **S&OP**: cards de DOS/WMAPE/Forecast Bias/Aderência/OTIF; scatter SKU × Bias/DOS; combo mensal (Volume Realizado vs Volume Forecast Base).
- **Commercial**: linha de Receita Realizada; barras de Share Volume por Canal; tabela por Modelo; cards de Concentração Top-3/Contas Ativas.
- **Demand Planning & FVA**: WMAPE/Forecast Bias; tabela por Modelo (WMAPE, Forecast Bias, Classe Acuracia); matriz ABC/XYZ foi removida (sem base).
- **Supply & Production**: cards de Utilização/Aderência/Ocupação Planta; tabelas por Planta/Modelo.
- **Distribuição, DRP & CS**: OTIF card por Regional; pivot DOS por Regional × Modelo.
- **Governança**: agora exibe documentação do modelo (relacionamentos) + cenários.

## Passo 4 — Ajustes finais
- Conferir títulos dos eixos (Mes_Ano), ordenação dos meses, sincronia dos slicers.
- Substituir o asset de imagem "Nestlé" pela identidade BYD (arquivo `Nestle_Corporate_DSP_Control_*.json` em StaticResources).
- Ajustar `dMetas` se os valores oficiais forem diferentes dos propostos (Margem Bruta 0,215 / OEE 0,85 / OTIF 0,95 / Nacionalização 0,52 / Aderência MPS 0,95).

## Observações de dados
- `Fato_Producao_Industrial` só tem PLT01/PLT02/PLT03 → `Share Producao Importada` (PLT00) fica em branco.
- `Fato_MarketShare_Concorrencia` tem só Out/25 e Out/26 → filtrar data explicitamente.
- `Fato_Global_BYD` mistura mensal/trimestral/anual → as medidas já filtram por `Tipo_Registro`.

## Artefatos
- Backup: `...\_backup_2026-11-27\`
- Mapeamento aplicado: `C:\Users\Note HP\AppData\Local\Temp\opencode\rebind.py` (log em `rebind_log.txt`)
- Medidas novas: `new_measures.dax` / `add_measures.cs`
