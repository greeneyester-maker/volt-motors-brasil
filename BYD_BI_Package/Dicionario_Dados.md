# 📖 DICIONÁRIO DE DADOS — BYD Brasil

**Fonte:** `BYD_DataWarehouse_StarSchema_BI-v3.xlsx`
**Tabelas:** 14 (7 dimensões + 5 fatos + 2 analíticas) + 1 calculada · **Campos:** 128 · **Medidas:** ~110
*Uso exclusivo para consulta — não altera relacionamentos.*

---

## 1. TABELAS DIMENSÃO (7)

### `dCalendario` — 24 linhas · 2025–2026 · PK `ID_Data`

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Data` | Texto | Chave competência `AAAAMM` (ex.: `202601`) |
| `Data_Competencia` | Data | 1º dia do mês — **tabela de datas marcada** |
| `Ano` | Inteiro | 2025 ou 2026 |
| `Mes_Num` | Inteiro | 1–12 |
| `Mes_Nome` | Texto | Abreviatura (`Jan`, `Fev`…) |
| `Mes_Ano` | Texto | Eixo cronológico curto (`Jan/25`) |
| `Trimestre` | Texto | `T1`–`T4` |
| `Semestre` | Texto | `S1`–`S2` |
| `Flag_Realizado` | Texto | `Realizado` (22 meses) ou `Forecast` (Nov/Dez-26). Segrega histórico vs S&OP futuro |
| `Flag_YTD_Out` | Texto | `Sim` = mês fechado disponível para comparativo (Jan–Out de cada ano) |
| `Dias_Uteis_Mes` | Inteiro | Dias úteis (20–23) |

### `dModelo` — 14 linhas · PK `ID_Modelo`

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Modelo` | Texto | `MOD01`–`MOD14` |
| `Modelo` | Texto | Nome comercial (Dolphin Mini, Song Pro DM-i…) |
| `Marca` | Texto | Sempre `BYD` |
| `Familia_Linha` | Texto | `Ocean`, `Dynasty`, `Off-Road / Picape`, `Comerciais Pesados` |
| `Categoria_Veiculo` | Texto | Automóveis & Comerciais Leves / Comerciais Pesados |
| `Segmento` | Texto | Hatch Subcompacto, SUV Médio, Sedã, Picape, Ônibus… |
| `Propulsao` | Texto | `BEV (100% Elétrico)`, `PHEV (Super Híbrido)`, `DMO (Híbrida Off-Road)` |
| `Origem_Producao` | Texto | Nacional (Camaçari/BA), Nacionalização Camaçari, Importado (China) |
| `ID_Planta_Principal` | Texto | FK → `dPlantas` (`PLT00`–`PLT04`) |
| `Preco_Publico_BRL` | Moeda | Preço de tabela |
| `Custo_Padrao_Unit_BRL` | Moeda | Custo padrão cadastrado |
| `Margem_Bruta_Padrao_Pct` | Decimal | Margem teórica de catálogo (fracção 0–1) |

### `dClientes` — 19 linhas · PK `ID_Cliente`

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Cliente` | Texto | `CLI01`–`CLI19` |
| `Nome_Cliente_Grupo` | Texto | Razão social / grupo |
| `Tipo_Cliente` | Texto | Grupo Concessionário, Locadora, Frota, Governo, Mobilidade por App |
| `ID_Canal_Padrao` | Texto | Canal atribuído ao cliente (atributo — **não usar como FK de filtro**) |
| `ID_Regional_Sede` | Texto | Regional atribuída (atributo) |
| `Qtd_Lojas_Operadas` | Inteiro | Lojas do grupo (0 para B2B/pesados) |
| `Tier_Estrategico` | Texto | Tier 1 Diamond / Tier 2 Gold / Tier 3 Silver / Key Account B2B / Corporate |
| `Desconto_Contratual_Pct` | Decimal | % contratual (0% varejo até 7,5% locadoras) |
| `Prazo_Pagamento_Dias` | Inteiro | Prazo de recebimento (7 a 45 dias) |

### `dPlantas` — 5 linhas · PK `ID_Planta`

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Planta` | Texto | `PLT00`–`PLT04` |
| `Nome_Planta` | Texto | Nome da unidade |
| `Cidade` / `UF` / `Pais` | Texto | Localização |
| `Ano_Inicio` | Inteiro | Ano de início de operação |
| `Status_Operacional` | Texto | Ativa / Em Nacionalização / Em Negociação |
| `Capacidade_Nominal_Ano` | Inteiro | Capacidade anual (un.) |
| `Empregos_Diretos` | Inteiro | Headcount direto |
| `Escopo_Produtivo` | Texto | O que a planta produz |

> PLT00 China (importados) · PLT01 Campinas (chassis + solar) · PLT02 Manaus (baterias LFP) · PLT03 Camaçari/BA (automóveis — ramp-up) · PLT04 Projeto comerciais (2028)

### `dRegional` — 5 linhas · PK `ID_Regional`

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Regional` | Texto | `REG01`–`REG05` |
| `Regional_Comercial` | Texto | Nome comercial da região |
| `Estados_Cobertos` | Texto | UFs atendidas |
| `Hub_Logistico_Principal` | Texto | Porto/pátio/hub de escoamento |
| `Qtd_Lojas_Auto_Oficial` | Inteiro | Concessionárias na região |
| `Qtd_Lojas_Comerciais_B2B` | Inteiro | Pontos B2B |
| `Lead_Time_Medio_Dias` | Inteiro | Lead time logístico médio (3 a 8 dias) |

### `dCanal` — 3 linhas · PK `ID_Canal`

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Canal` | Texto | `CAN01`–`CAN03` |
| `Canal_Venda` | Texto | Varejo (B2C), Venda Direta & Frotas (B2B), Comerciais Pesados & Licitações |
| `Descricao_Operacional` | Texto | Detalhamento do canal |
| `Share_Target_2026_Pct` | Decimal | Meta de mix para 2026 (60% / 35% / 5%) |

### `dConcorrentes` — 10 linhas · PK `ID_Montadora`

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Montadora` | Texto | `MNT01`–`MNT10` |
| `Montadora` | Texto | FIAT, VW, GM, **BYD**, Hyundai, Toyota, GWM, Renault, Jeep, Honda |
| `Grupo_Automotivo` | Texto | Stellantis, VW Group, GM, BYD Auto… |
| `Origem_Matriz` | Texto | País da matriz |
| `Foco_Eletrificacao` | Texto | Híbrido Leve, Combustão/Flex, 100% NEV… |
| `Flag_BYD` | Texto | `BYD` (MNT04) ou `Concorrente` — isola a BYD sem filtro manual |

---

## 2. TABELAS FATO (5)

### `Fato_Vendas_SOP_DRE` — 4.752 linhas · Grão: Data × Modelo × Cliente × Regional × Canal

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Data`, `ID_Modelo`, `ID_Cliente`, `ID_Regional`, `ID_Canal` | Texto | 5 FKs |
| `Volume_Forecast_SOP` | Inteiro | Volume previsto pelo S&OP |
| `Volume_Realizado` | Inteiro | Volume efetivamente vendido |
| `Volume_Ano_Anterior` | Inteiro | Mesmo período do ano anterior (base YoY) |
| `Preco_Unitario_Liquido_BRL` | Moeda | Preço líquido praticado (já com desconto do canal) |
| `Custo_Unitario_CMV_BRL` | Moeda | CMV unitário aplicado |
| `Receita_Forecast_BRL` | Moeda | Receita prevista |
| `Receita_Realizada_BRL` | Moeda | Receita realizada |
| `CMV_Realizado_BRL` | Moeda | Custo da mercadoria vendida realizado |
| `Margem_Bruta_Realizada_BRL` | Moeda | Receita − CMV |

### `Fato_Producao_Industrial` — 93 linhas · Grão: Data × Planta × Modelo

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Data`, `ID_Planta`, `ID_Modelo` | Texto | FKs |
| `Capacidade_Instalada_Mes` | Inteiro | Capacidade do mês |
| `Producao_Planejada_MPS` | Inteiro | Plano mestre de produção |
| `Producao_Realizada` | Inteiro | Produção efetiva (0 em Nov/Dez-26) |
| `Volume_Nacionalizado` | Inteiro | Unidades com conteúdo local |
| `Indice_Nacionalizacao_Pct` | Decimal | % nacionalizado (sobe 0,25 → 0,38 → 0,52) |
| `Horas_Disponiveis` | Número | Horas-homem disponíveis |
| `Horas_Operadas` | Número | Horas efetivamente operadas |
| `OEE_Eficiencia_Pct` | Decimal | OEE (0–1) |

### `Fato_Logistica_Estoque` — 550 linhas · Grão: Data × Regional × Modelo

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Data`, `ID_Regional`, `ID_Modelo` | Texto | FKs |
| `Estoque_Patio_Unidades` | Inteiro | Estoque em pátio |
| `Estoque_Transito_Maritimo` | Inteiro | Estoque em trânsito marítimo |
| `Demanda_Diaria_Media` | Número | Demanda média diária |
| `DOS_Dias_Cobertura` | Número | Dias de cobertura calculados na fonte |
| `Pedidos_Entregues_Prazo` | Inteiro | Pedidos no prazo |
| `Pedidos_Totais` | Inteiro | Total de pedidos |
| `OTIF_Pct` | Decimal | On-Time In-Full (0–1) |
| `Custo_Logistico_Total_BRL` | Moeda | Custo logístico total |

### `Fato_MarketShare_Concorrencia` — 20 linhas · Grão: Data × Montadora (só Out/25 e Out/26)

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Data`, `ID_Montadora` | Texto | FKs |
| `Posicao_Ranking` | Inteiro | Posição no ranking do mês |
| `Emplacamentos_Geral` | Inteiro | Emplacamentos totais |
| `Mercado_Total_Geral_Mes` | Inteiro | **Mercado total do mês — repete em 10 linhas, nunca some direto** |
| `Market_Share_Geral_Pct` | Decimal | Share geral |
| `Emplacamentos_Varejo` | Inteiro | Emplacamentos no varejo |
| `Mercado_Total_Varejo_Mes` | Inteiro | Mercado varejo do mês (também repetido) |
| `Share_Varejo_Pct` | Decimal | Share no varejo |

### `Fato_Global_BYD` — 14 linhas · ⚠️ desconectada de `dModelo`

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Data` | Texto | FK → `dCalendario` |
| `ID_Modelo` | Texto | `MOD01/04/06` (3 linhas) ou `TODOS` (11 linhas) |
| `Tipo_Registro` | Texto | `Mensal_NEV`, `Trimestral_NEV`, `Semestral_Exportacao`, `Anual_NEV`, `Anual_Modelo`, `Anual_Submarcas` |
| `Escopo_Geografico` | Texto | `Global` ou `Fora da China` |
| `Item_Descricao` | Texto | Descrição do marco |
| `Volume_Global_Unidades` | Inteiro | Volume global |
| `Variacao_YoY_Pct` | Decimal | Variação YoY quando informada |
| `Fonte_NotebookLM` | Texto | Fonte da informação |

> **Cuidado:** some apenas `Tipo_Registro = "Mensal_NEV"` para volume mensal — senão duplica.

---

## 3. TABELAS ANALÍTICAS (2, desconectadas)

### `Cenarios_Tradeoff` — 3 linhas · PK `ID_Cenario`

| Campo | Tipo | Descrição |
|---|---|---|
| `ID_Cenario` | Texto | `CEN01`–`CEN03` |
| `Nome_Cenario` | Texto | Base Oficial / Aceleração 2027 / Expansão Rede |
| `Premissa_Nacionalizacao_Camacari` | Texto | Premissa do cenário |
| `Impacto_Receita_BRL` | Moeda | Impacto em receita (0, 420 mi, 680 mi) |
| `Impacto_Margem_p_p` | Decimal | Impacto em margem em pontos percentuais |
| `DOS_Projetado` | Número | Dias de cobertura projetados |
| `Recomendacao_Executiva` | Texto | Recomendação da diretoria |

### `Modelo_Relacionamentos_Star` — 14 linhas
Documentação do próprio schema: `Tabela_Dimensao_1`, `Chave_Primaria_PK`, `Tabela_Fato_Muitos`, `Chave_Estrangeira_FK`, `Cardinalidade`, `Direcao_Filtro`, `Regra_Calculo_DAX`.

### `dMetas` — 2 colunas (calculada em DAX)

| Campo | Tipo | Descrição |
|---|---|---|
| `Indicador` | Texto | Margem Bruta, OEE, OTIF, Nacionalizacao, Aderencia MPS |
| `Meta` | Decimal | Valor-alvo |

---

## 4. MEDIDAS (110)

### 📁 `_Medidas_Vendas_DRE` — 23 medidas

| Medida | O que faz |
|---|---|
| `Receita Realizada` | Soma da receita realizada |
| `Receita Realizada YTD Fechado` | Receita apenas dos meses fechados (`Flag_YTD_Out = "Sim"`) |
| `Receita Forecast` | Receita prevista pelo S&OP |
| `Margem Bruta Realizada` | Soma da margem bruta em R$ |
| `Margem Bruta Percentual` | Margem ÷ Receita — principal KPI de rentabilidade |
| `Volume Realizado` | Unidades vendidas |
| `Volume Realizado YTD Fechado` | Unidades dos meses fechados |
| `Volume Ano Anterior` | Unidades do ano anterior (base YoY) |
| `YoY Volume Percentual` | Crescimento de volume vs. ano anterior |
| `CMV Realizada` | Custo da mercadoria vendida em R$ |
| `CMV Percentual Receita` | CMV ÷ Receita (quanto da receita vira custo) |
| `Preco Medio Unitario` | Ticket médio praticado (Receita ÷ Volume) |
| `Margem Unitaria` | Lucro bruto por unidade vendida |
| `Receita Ano Anterior Estimada` | Receita do ano anterior reconstruída (Volume AA × Preço) |
| `Receita YoY Percentual` | Crescimento de receita vs. ano anterior |
| `Receita MoM Percentual` | Variação de receita mês a mês |
| `Desconto Medio Ponderado` | Desconto médio ponderado por volume vendido |
| `Indice Preco Praticado` | Preço praticado ÷ preço de tabela (100% = sem desconto) |
| `Receita por Loja` | Receita ÷ lojas operadas — produtividade da rede |
| `Volume por Loja` | Unidades por loja — giro do canal B2C |
| `Prazo Medio Recebimento` | Prazo médio de recebimento ponderado por volume |
| `Mix de Volume Modelo` | Participação do volume do modelo no total |
| `Share Receita B2C` | % da receita vinda do varejo (CAN01) |

### 📁 `_Medidas_SOP_Demanda` — 12 medidas

| Medida | O que faz |
|---|---|
| `WMAPE` | **Erro médio ponderado de previsão** — acurácia do S&OP |
| `Forecast Bias` | **Viés da previsão** (+ = superestimou, − = subestimou) |
| `Volume Forecast Base` | Volume previsto pelo S&OP |
| `Erro Absoluto Total` | Soma \|Realizado − Forecast\| |
| `Aderencia S&OP` | Realizado ÷ Forecast (100% = aderência perfeita) |
| `Desvio Volume Unidades` | Diferença absoluta Realizado − Forecast |
| `Desvio Volume Percentual` | Mesma diferença em % |
| `Acuracia S&OP` | 1 − WMAPE (% de acerto) |
| `Classe Acuracia` | Classifica WMAPE em Excelente / Bom / Atenção / Crítico |
| `Volume Medio 3M` | Média móvel de 3 meses — suaviza sazonalidade |
| `Volume MoM Percentual` | Variação de volume mês a mês |

### 📁 `_Medidas_Industria_OEE` — 14 medidas

| Medida | O que faz |
|---|---|
| `OEE Medio` | Eficiência global dos equipamentos |
| `Utilizacao Capacidade` | Produção real ÷ capacidade instalada |
| `Aderencia MPS` | Produção real ÷ plano mestre (100% = cumpriu o MPS) |
| `Indice Nacionalizacao` | % de conteúdo nacional na produção |
| `Producao Industrial` | Unidades produzidas |
| `Producao Planejada` | Unidades planejadas no MPS |
| `Capacidade Instalada` | Capacidade produtiva do período |
| `Volume Nacionalizado Un` | Unidades com conteúdo local |
| `Ociosidade Capacidade` | Capacidade ociosa (instalada − produzida) |
| `Gap MPS Unidades` | Quanto deixou de produzir vs. plano |
| `Cobertura Producao vs Vendas` | Produção ÷ vendas (>100% = estoque subindo) |
| `Utilizacao Horas` | Horas operadas ÷ horas disponíveis |
| `Producao Camacari` | Produção da PLT03 (Camaçari) |
| `Share Producao Importada` | % da produção vinda da China (PLT00) |

### 📁 `_Medidas_Logistica_OTIF` — 20 medidas

| Medida | O que faz |
|---|---|
| `Estoque Total` | Pátio + trânsito marítimo |
| `Estoque Patio` | Estoque disponível em pátio |
| `Estoque Transito` | Estoque no mar |
| `DOS Medio Ponderado` | **Dias de cobertura** ponderado pela demanda |
| `DOS Patio` | Cobertura apenas do estoque em pátio |
| `DOS Transito` | Cobertura do estoque em trânsito |
| `Cobertura Transito Percentual` | % do estoque que está no mar |
| `Demanda Diaria Media` | Demanda média diária |
| `Pedidos Totais` / `Pedidos no Prazo` | Base do OTIF |
| `Pedidos em Atraso` | Pedidos fora do prazo |
| `OTIF` | **Nível de serviço** — pedidos no prazo ÷ total |
| `Classe OTIF` | Classifica em Excelente / Na Meta / Atenção / Crítico |
| `Status OTIF` | Semáforo verde/amarelo/vermelho |
| `Status DOS` | Semáforo de cobertura (30–40 dias = saudável) |
| `Custo Logistico Total` | Custo logístico em R$ |
| `Custo Logistico por Unidade` | Custo ÷ volume vendido — custo unitário logístico |
| `Custo Logistico Percentual Receita` | Peso do logístico na receita |
| `Lead Time Medio Regional` | Lead time médio das regiões filtradas |

### 📁 `_Medidas_MarketShare_Global` — 19 medidas

| Medida | O que faz |
|---|---|
| `Mercado Total Geral` | Mercado total (soma mensal, sem duplicar) |
| `Market Share BYD Geral` | **Posicionamento da BYD no mercado geral** |
| `Volume Global NEV` | Volume global NEV mensal da matriz |
| `Emplacamentos Geral Montadora` | Emplacamentos da montadora filtrada |
| `Emplacamentos BYD Geral` | Emplacamentos da BYD |
| `Mercado Total Varejo` | Mercado do varejo |
| `Emplacamentos BYD Varejo` | Emplacamentos BYD no varejo |
| `Market Share BYD Varejo` | Share BYD no varejo |
| `Posicao Ranking BYD` | Posição da BYD no ranking |
| `Lider Emplacamentos` | Emplacamentos da marca líder |
| `Market Share Lider` | Share da marca líder |
| `Gap Share vs Lider` | Distância (em p.p.) até o líder |
| `Ranking Montadora` | Ranking dinâmico por emplacamentos |
| `Market Share BYD MoM` | Evolução do share mês a mês |
| `Volume Global Anual 2025` | Total global BYD 2025 |
| `Exportacoes Globais` | Exportações 1º semestre 2026 |
| `Participacao Brasil Global` | Peso do Brasil no volume global da marca |

### 📁 `_Medidas_Cenarios_Tradeoff` — 11 medidas

| Medida | O que faz |
|---|---|
| `Cenario Selecionado` | ID do cenário escolhido na segmentação |
| `Nome Cenario` / `Premissa Cenario` / `Recomendacao Cenario` | Textos do cenário selecionado |
| `Impacto Receita Cenario` | Impacto em receita do cenário |
| `Impacto Margem Cenario` | Impacto em margem (p.p.) |
| `DOS Projetado Cenario` | Cobertura projetada no cenário |
| `Receita Projetada Cenario` | Receita atual + impacto |
| `Margem Projetada Cenario` | Margem atual + impacto |
| `Melhor Cenario Receita` | Maior impacto de receita entre os cenários |
| `Status Cenario` | Classifica o cenário em Recomendado / Viável / Neutro |

### 📁 `_Medidas_Metas` — 10 medidas

| Medida | O que faz |
|---|---|
| `Meta Margem Bruta` | Meta de margem (22%) lida de `dMetas` |
| `Meta OEE` | Meta de OEE (85%) |
| `Meta OTIF` | Meta de OTIF (95%) |
| `Meta Nacionalizacao` | Meta de nacionalização (52%) |
| `Meta Aderencia MPS` | Meta de aderência ao MPS (98%) |
| `Atingimento Margem` | Margem ÷ meta (% de cumprimento) |
| `Atingimento OTIF` | OTIF ÷ meta |
| `Status Margem` | Semáforo da margem |
| `Status Nacionalizacao` | Semáforo da nacionalização |
| `Status OEE` | Semáforo do OEE |

### 📁 `_Medidas_Utilitarias` — 3 medidas

| Medida | O que faz |
|---|---|
| `Meses com Dados` | Quantidade de meses com venda |
| `Ultimo Mes Realizado` | Último mês com `Flag_Realizado = "Realizado"` |
| `Flag Periodo` | Diz se o período filtrado é Realizado ou Forecast |

---

## 5. REGRAS DE OURO DO MODELO

| # | Regra | Por quê |
|---|---|---|
| 1 | Filtre `Flag_Realizado = "Realizado"` para KPIs de performance | Evita contaminar com meses previstos |
| 2 | Use `Flag_YTD_Out = "Sim"` em comparativos fechados | Nov/Dez ainda não estão fechados |
| 3 | **Nunca** `SUM()` de `Mercado_Total_*` direto da fato | O valor repete em 10 montadoras — usaria 10× |
| 4 | `Fato_Global_BYD` fica **solta** | `ID_Modelo = "TODOS"` não existe em `dModelo` |
| 5 | `Cenarios_Tradeoff` e `Modelo_Relacionamentos_Star` ficam **soltas** | São analíticas, não se relacionam ao Star |
| 6 | Toda medida mora em `@Medidas` | Centraliza manutenção |

---

## 6. MAPA DE RELACIONAMENTOS (14)

| Dimensão (PK) | Fato (FK) | Card. |
|---|---|---|
| `dCalendario[ID_Data]` | Fato_Vendas_SOP_DRE, Fato_Producao_Industrial, Fato_Logistica_Estoque, Fato_MarketShare_Concorrencia, Fato_Global_BYD | 1:* |
| `dModelo[ID_Modelo]` | Fato_Vendas_SOP_DRE, Fato_Producao_Industrial, Fato_Logistica_Estoque | 1:* |
| `dClientes[ID_Cliente]` | Fato_Vendas_SOP_DRE | 1:* |
| `dRegional[ID_Regional]` | Fato_Vendas_SOP_DRE, Fato_Logistica_Estoque | 1:* |
| `dPlantas[ID_Planta]` | Fato_Producao_Industrial | 1:* |
| `dCanal[ID_Canal]` | Fato_Vendas_SOP_DRE | 1:* |
| `dConcorrentes[ID_Montadora]` | Fato_MarketShare_Concorrencia | 1:* |

> **Não relacionar:** `Fato_Global_BYD ↔ dModelo` (causa `TODOS`), `Cenarios_Tradeoff`, `Modelo_Relacionamentos_Star`.

---

*Arquivo gerado em 27/11/2026 — BYD BI Package.*