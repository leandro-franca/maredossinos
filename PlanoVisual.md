## Para observar na versão 1.80

- 1.75 · Saque do Poente. A Mestra abre os cotovelos para embainhar a espada. A manga gira com um pequeno atraso quando o pulso muda de direção.
- 1.76 · Passos laterais. O tecido se acumula acima dos joelhos e acompanha a transferência de peso da protagonista.
- 1.77 · Trilha. Pequenos tufos e sombras de contato integram os grupos de pedras ao chão.
- 1.78 · Vale. Cedros em profundidade se deslocam em relação às montanhas quando a câmera se move. A filtragem das três vistas secundárias foi ajustada.
- 1.79 · Retratos. As faces ganharam sombras no queixo e luz no nariz. A tensão nas sobrancelhas e nas pálpebras diminui aos poucos depois do impacto.
- 1.80 · Leitura das mãos. A manga da Mestra recua nas defesas e nos cortes. A luz no ombro azul da protagonista destaca o braço contra a capa.

A edição Windows usa o executável e os recursos da 1.74 com o código C# recompilado localmente. Os comparadores e os scripts de teste ficam fora do ZIP.

## Teste visual no Windows

Cinco voltas de 36 ângulos a 2560 × 1600 depois do aquecimento. As medianas foram de 5,765 ms na 1.74 e 6,099 ms na 1.80. Os tempos incluem sincronização de renderização. Não representam FPS durante uma partida.

O estudo de 222 quadros a 30 quadros por segundo acompanhou o ponto mais baixo das duas camadas de tecido e a distância entre as faíscas e o centro curvo das duas espadas em três parries. O bloqueio foi medido separadamente a 6 ms do impacto. Esses testes não abrangem todas as distâncias e combinações de movimento.

Para comparar, abra Movimento-1.80.html na pasta Builds e selecione Dividir tela. A versão anterior aparece do lado esquerdo. O botão Aterrissagem mostra o retorno ao chão no Abalo do Vale. As sequências são dirigidas e os efeitos de vento podem variar.

A menor altura do tecido na sequência da 1.80 foi de 0,01526 unidade acima do plano de chão. As distâncias máximas medidas entre a origem das faíscas e as lâminas, e entre os pontos das mãos e o cabo, foram inferiores a 0,000001 unidade nos três parries. Os dois testes de captura registraram um aviso de memória temporária de upload do Direct3D 12 durante a renderização em lote.

O comparador Comparar-1.80.html inclui 33 pares de capturas. Para conferir a antecipação e a saída do saque, alterne entre Preparação e Saque. Observe também as mãos no bloqueio de perfil e a margem da trilha nas vistas laterais.

## Histórico dos ciclos anteriores

## Para observar na versão 1.74

- 1.71 — A saia da Mestra acompanha a velocidade do salto. As pregas se abrem e a sobreposição de seda assenta depois dos pés.
- 1.72 — A trança ganhou contorno fino e fios de sombra na face posterior para se destacar contra a grama.
- 1.73 — As duas lâminas agora consideram a curvatura do aço ao encontrar a origem das faíscas. A posição da mão de apoio vem do eixo local do cabo.
- 1.74 — A luz quente e o sombreado das pregas acompanham a direção do poente nas três cores do quimono.

Esta edição Windows usa o jogador e os recursos da 1.70 com o código C# recompilado localmente. O comparador e o estudo lateral de movimento ficam fora do ZIP do jogo. As câmeras de estudo e as medições só existem nos testes.

## Teste visual no Windows

Cinco voltas de 36 ângulos a 2560 × 1600 depois do aquecimento. As medianas foram de 5,871 ms na 1.70 e 5,774 ms na 1.74. Os tempos incluem sincronização de renderização. Não representam FPS durante uma partida.

O estudo de 222 quadros a 30 quadros por segundo acompanhou o ponto mais baixo das duas camadas de tecido e a distância entre as faíscas e o centro curvo das duas espadas em três parries. O bloqueio foi medido separadamente a 6 ms do impacto. Esses testes não abrangem todas as distâncias e combinações de movimento.

Para comparar, abra Movimento-1.74.html na pasta Builds e selecione Dividir tela. A versão anterior aparece do lado esquerdo. O botão Aterrissagem mostra o retorno ao chão no Abalo do Vale. As sequências são dirigidas e os efeitos de vento podem variar.

## Próximos estudos

- 1.75 — Conferir a manga da Mestra e o punho durante o saque com câmera em três quartos.
- 1.76 — Ajustar as dobras da calça da protagonista durante passos laterais.
- 1.77 — Estudar a sombra de contato nas pedras e a transição da grama para a trilha.
- 1.78 — Rever a textura e o contraste das montanhas laterais em movimento.

## Histórico até a 1.70

## Para observar na versão 1.70

- 1.65 — Ajustes no contorno dos dedos e no sombreado junto ao cabo das espadas.
- 1.66 — A trança reage à velocidade de giro da cabeça. Fios soltos, o laço e os detalhes em cobre acompanham a ponta.
- 1.67 — Novas facetas na lâmina e reflexos que acompanham a curva do aço.
- 1.68 — A capa cai mais atrás dos ombros. Tons de sombra na nuca e variações de vermelho nas dobras.
- 1.69 — Abertura dos olhos e movimento das sobrancelhas durante esforço, impacto e recuperação.
- 1.70 — Comparador com 18 enquadramentos e estudo lateral em câmera lenta disponíveis na pasta Builds, fora do ZIP.

A versão Windows reutiliza o jogador e os recursos da 1.64 com o código C# recompilado localmente. A câmera lateral, os controles de reprodução e as poses de estudo são exclusivos das prévias.

## Teste visual no Windows

Em cinco voltas de 36 ângulos a 2560 × 1600, depois do aquecimento, as medianas foram de 5,932 ms na 1.64 e 6,025 ms na 1.70. O percurso inclui sincronização e captura no jogador de teste. Não equivale à taxa de quadros de uma partida.

Os testes de combate, modo Sávio e apoio dos pés passaram nas duas variantes. A comparação de imagens usa poses dirigidas e o estudo de movimento contém 222 quadros. O botão de velocidade controla apenas a reprodução no navegador.

## Próximos estudos

- 1.71 — Revisar o movimento da barra do quimono e a distância até o chão durante a aterrissagem.
- 1.72 — Refinar os fios da trança contra a grama clara em todas as câmeras.
- 1.73 — Examinar a ponta das espadas e o contato dos punhos durante o bloqueio visto de frente e de perfil.
- 1.74 — Comparar a distribuição de luz na arena em quatro direções, preservando o sol e o contraste dos personagens.

## Histórico até a 1.64

## Para observar na versão 1.64

- 1.61 — Hastes simplificadas fora do miolo da arena, a partir de 7,8 m do centro. O recorte das plumas e a distribuição de plantas foram preservados.
- 1.62 — Tiras de couro, filete e rebite no pulso da protagonista. A rotação do punho reage à pressão sobre o cabo.
- 1.63 — Mechas finas nas duas silhuetas com atraso em relação ao cabelo principal.
- 1.64 — Meia-sombra sob as sobrancelhas da Mestra e mudança de abertura dos olhos na retirada da venda.

Esta edição Windows usa o jogador e os recursos da 1.60 com o código C# recompilado localmente. A pasta do jogo não contém o programa de captura usado nos testes.

## Ensaio local do jogador Windows

Percurso automatizado de 36 ângulos em 2560 × 1600, uma volta de aquecimento e cinco medidas por versão. As duas variantes executaram os mesmos testes em processos separados. Os tempos incluem a sincronização de renderização e não representam FPS de uma partida.

| Versão | Mediana por quadro | Triângulos das duas camadas de vegetação |
|---|---|---|
| 1.60 | 5,776 ms | 233.194 |
| 1.64 | 5,787 ms | 215.418 |

A diferença de 0,011 ms ficou dentro da variação observada. A economia foi de 17.776 triângulos e não demonstrou ganho mensurável de velocidade. Mantida a distribuição de plantas em duas malhas.

## Próximos testes visuais

- 1.65 — Avaliar em câmera lenta o polegar da mão de apoio durante o saque e a cobertura dos punhos pela manga.
- 1.66 — Comparar a trajetória da ponta da trança com a direção da cabeça depois de um parry.
- 1.67 — Estudar os reflexos nas duas lâminas contra fundos claros e escuros, mantendo os tempos de contato.

## Histórico do projeto até 1.60

## Para observar na versão 1.60

- 1.54 — O emblema acompanha a diagonal do tecido. O cantil recebeu um aro rebitado e uma presilha de couro.
- 1.55 — O quimono combina o desenho de ginkgo com hastes curvas e intervalos de tecido escuro.
- 1.56 — A Mestra repousa a espada mais perto do quadril. A protagonista abre a base e abaixa um pouco o punho.
- 1.57 — Flores entre o musgo do portal, relevo no rosto e detalhe no lenço da estátua.
- 1.58 — O molde da capa é calculado uma vez. A ondulação continua em tempo real.
- 1.59 — A projeção do emblema foi revista em câmera de duelo. O comparador na pasta Builds permite alternar a referência entre 1.38 e 1.53.
- 1.60 — Conferência de poses, abertura, duelo, resultados, reinício e pacote Windows. O comparador e os vídeos ficam fora do ZIP jogável.


## Para observar na versão 1.53

- 1.39 a 1.43 — O arquivo Aurora.blend reúne ajustes no rosto, cabelo, volumes do tronco, mangas e faixa dos dois duelistas.
- 1.44 a 1.46 — A capa ganhou um disco bordado e bordas rasgadas. A saia da Mestra ganhou volume e pregas. Observe como os contornos mudam contra o céu.
- 1.47 a 1.49 — Transferência de peso nos passos, trajetórias dos golpes e reação dos braços e da lâmina ao aparar.
- 1.50 a 1.52 — Plumas, flores, pedras, placas do santuário, vento, névoa, água e faíscas de contato.
- 1.53 — Acabamento dos medidores, molduras e títulos. As capturas de estudo e o vídeo usam poses dirigidas na Unity. A câmera de jogo pode mostrar outros ângulos.


## Verificação da 1.60

Cinco repetições de 36 ângulos em 2560 × 1600 no editor Unity, com aquecimento. A mediana passou de 4,998 ms na 1.38 a 5,391 ms na 1.53 e 5,633 ms na 1.60. O último ensaio registrou 1787 MiB de mediana alocada pela Unity. A memória inclui o editor. Os tempos incluem animação, renderização e leituras de sincronização. Não representam FPS de partida.

## 1.61 em estudo | Cobertura da vegetação

O script ArtSource/verge.py extrai os geradores em C# de Coast e Silvergrass, executa a geometria com Mono e UnityEngine e simula a visibilidade em planta. Para repetir, execute na raiz do projeto Unity

```
python ArtSource/verge.py "C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data"
```

O relatório Library/Verge/coverage.csv contém 1.080 registros de duas camadas, cinco divisões do terreno, três distâncias e 36 direções. Foram contados 73.696 triângulos de plumas e 159.498 de hastes e folhas. O modelo usa uma margem de 1,5 m para o vento, projeção horizontal aproximada e não simula sombras, oclusão ou a carga de trabalho da GPU.

| Lado do setor | Triângulos incluídos a 4 m | A 7 m | A 10 m | Setores visíveis a 7 m em média |
|---|---|---|---|---|
| Camadas inteiras | 100% | 100% | 100% | 2 |
| 8 m | 82,6% | 87,9% | 94,7% | 22,8 |
| 4 m | 70,5% | 81,8% | 89,7% | 69,3 |
| 3 m | 65,4% | 77,5% | 87,6% | 109,8 |

Na versão 1.60 as duas camadas seguem inteiras. O próximo ensaio deve comparar níveis de detalhe das hastes distantes, observando o contorno e a estabilidade em movimento. Só adotar se o custo medido melhorar na Unity.

## Próximos estudos

1.62. Rever o contato dos dedos no cabo e o movimento dos punhos sob a manga em câmera lenta.
1.63. Trabalhar as mechas do cabelo curto contra o céu e conferir a silhueta após uma esquiva.
1.64. Conferir a sombra de contato no rosto da Mestra antes e depois da retirada da venda.

# Maré dos Sinos | Reflexos da Travessia

## Entrega Windows 1.38

As etapas 1.29 a 1.38 formam uma única atualização. A distribuição 1.28 foi preservada. O arquivo editável continua sendo ArtSource/Travessia.blend. O exportador valida a correspondência dos dedos e permite conferir as 22 partes sem alterar o binário.

Para reproduzir o estudo, abra Builds/Comparar-1.38.html no diretório das duas coleções de PNG e MP4. A divisão compara a mesma cena em cada versão. O vento e o tempo de atualização no editor variam entre capturas. Os dois filmes têm uma coreografia de 492 quadros a 30 quadros por segundo. O áudio da prévia foi montado com os efeitos do jogo. A opção Composição usa uma lente de estudo, enquanto Camera-v1.38.png usa o enquadramento 5.

### Observação da esquiva

Para inspecionar a transição, a cena de teste moveu a viajante nas duas direções com a curva senoidal de 0,36 s usada pela esquiva. Foram amostradas poses a cada 0,05 s. A menor distância entre os centros das mãos e o pivô do joelho direito foi de 0,183 m à esquerda e 0,181 m à direita após antecipar a elevação da espada. É uma medida entre articulações. Ela não exclui interseções entre as superfícies ou entre amostras. Os dois estudos laterais são PassoEsquerdo-v1.38.png e PassoDireito-v1.38.png.

### Custo de renderização

Cinco passagens de 36 vistas no editor em 2560 × 1600, após aquecimento, com atualização de pose e leitura de um pixel a cada seis vistas.

| Versão | Mediana por vista | Alocação mediana do editor |
|---|---:|---:|
| 1.28 | 5,292 ms | 1588 MiB |
| 1.38 final | 4,998 ms | 1679 MiB |

O ensaio anterior da 1.38 registrou 5,208 ms e 1631 MiB. A sessão e seus caches influenciam essas métricas. Medir FPS e memória numa partida no executável separadamente. As planilhas brutas ficam em Library/Render-1.28.csv e Library/Render-1.38.csv.

# Maré dos Sinos | Travessia

## 1.20 a 1.28 | Entrega conjunta

Mãos e cotovelos, cabelo ao vento, pano da capa e tratamento de luz, reflexo do parry, soltura da venda, bordados nos punhos e atraso das mechas. A referência é o duelo no campo de capim ao pôr do sol. O arquivo Comparar-1.28.html permite alternar os estudos em poses equivalentes. Os retratos e o vídeo foram encenados na Unity.

Ensaio no editor em 2560 × 1600, cinco passagens de 36 vistas. Mediana na 1.28 antes do ajuste final da torção da venda de 5,292 ms por quadro e 1588 MiB alocados no editor. A 1.19 registrou 5,140 ms e 1544 MiB. Os valores incluem caches e sincronização de leitura. Medir uma partida no executável separadamente.

# Maré dos Sinos | Direção visual da 1.10 à 1.19

## Registro da entrega

A 1.19 reúne o trabalho visual das etapas 1.11 a 1.19 em uma única distribuição Windows. A 1.10 permanece disponível. As capturas Poente usam a câmera C, e Estudo usa um enquadramento exclusivo de comparação. Os retratos e a prévia são encenados na Unity. O projeto usa o modelo editável ArtSource/Poente.blend.

No editor, a mediana de cinco passagens de 36 vistas em 2560 × 1600 foi de 4,963 ms por quadro na 1.10 e de 5,140 ms na 1.19. Cada passagem incluiu atualização de pose, renderização em textura e sincronização por leitura de um pixel a cada seis vistas. A alocação total mediana do editor foi de 1500 MiB e 1544 MiB, respectivamente. A medição inclui o próprio editor e seus caches. O teste não mede o FPS do jogo em uma partida completa.

As próximas verificações manuais são a posição da mão de trás junto ao joelho, o movimento do tecido durante viradas bruscas e a leitura dos dedos e do olhar na retirada da venda.

## Referência

A imagem conceitual da luta no campo ao pôr do sol orienta as proporções, materiais, silhuetas e a luz. A captura Builds/Poente-v1.9.png é a referência de partida do jogo. A câmera normal de combate tem prioridade sobre os retratos.

## 1.10 · Empunhadura e linha dos braços
Separar pulso, centro do cabo e rotação da mão. Dar aos ombros uma parte do alcance dos cortes. Refinar contato e sombra entre os dedos. Atenuar movimentos bruscos nas extremidades da capa e da trança. Conferir guarda, parry, saque e retirada da venda em câmera próxima e normal.

## 1.11 · Escultura da protagonista
Revisar a malha fonte no Blender. Buscar o pescoço parcialmente coberto, os ombros estreitos, o tronco curto, a cintura marcada e a base ampla de calças da referência. Manter a altura física e a posição da lâmina. Comparar frente, costas e três quartos em silhueta, com e sem capa.

## 1.12 · Rosto e cabelo da protagonista
Reesculpir mandíbula, nariz, pálpebras e orelhas. Separar a franja da massa do cabelo e quebrar a linha da nuca em mechas assimétricas. Preservar o cabelo curto e escuro. Conferir perfil, piscada e virada rápida contra o sol.

## 1.13 · Roupa da protagonista
Modelar mangas largas com punho, túnica índigo, cinto sobreposto, cantil de latão, tecido claro acumulado nos joelhos e faixas nas botas. Conferir se a leitura das pernas se mantém no agachamento e no salto.

## 1.14 · Capa vermelha
Reconstruir o caimento desde a gola até a barra irregular, com o disco dourado deslocado pela perspectiva. Separar dobra principal e pontas soltas. Verificar se o tecido deixa a espada e o braço da frente visíveis no avanço e na esquiva lateral.

## 1.15 · Escultura da Mestra
Alongar a silhueta pela disposição das camadas do quimono. Recriar gola cruzada, mangas profundas, faixa vinho e motivos dourados de capim na barra. Manter as três cores de fase identificáveis. Conferir as mãos no saque e a bainha durante o giro.

## 1.16 · Expressão da Mestra
Refinar planos do rosto, sobrancelhas, raízes do cabelo branco, trama da trança, laço e contato da venda. Inspecionar quadro a quadro a transição para a terceira fase, sobretudo dedos, olhos e a passagem da faixa pelas têmporas.

## 1.17 · Animação corporal
Trabalhar quadril, coluna, escápulas, peso sobre os pés e desaceleração das poses. Conferir em velocidade normal e lenta os mesmos golpes nas duas versões. Manter os quadros de impacto, alcance e janelas de defesa.

## 1.18 · Luz e cenário
Preservar o disco solar. Equilibrar reflexos quentes nas bordas das personagens, sombra nas dobras e contato com o chão. Rever a escala das plumas, pedras e oclusão da câmera. Conferir a volta completa da arena, com atenção às junções entre pinturas.

## 1.19 · Acabamento e validação
Harmonizar contornos, contraste dos rostos e faíscas das lâminas. Revisar a cena em movimento com HUD, Original e Sávio, e comparar tempo de quadro e memória com a 1.9 na mesma resolução e percurso. Publicar capturas pareadas, vídeo e pacote Windows após os testes.

## Critérios comuns

- Usar poses equivalentes em 2560 × 1600 e o mesmo enquadramento para avaliar cada alteração. Separar capturas encenadas do teste jogável.
- Conferir a leitura da antecipação sem alerta vermelho e o retorno à guarda após um parry.
- Preservar a lógica de combate, os dois modos e a câmera escolhida. Registrar alterações de jogabilidade em uma frente separada.
- Medir desempenho antes de afirmar ganho. O relato de 160 FPS na máquina do jogador serve de referência, sem garantia para a resolução e a cena de cada teste.
- Guardar uma versão anterior jogável e a fonte editável dos modelos. Se uma pose regredir, revisar a etapa antes de consolidar o próximo pacote.

