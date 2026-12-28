## Aurora | 1.53 e 1.60

A fonte atual é Aurora.blend. Para exportar as edições, execute na raiz do projeto Unity com o Blender 5.1 disponível no PATH.

```
blender -b ArtSource/Aurora.blend --python-exit-code 1 --python ArtSource/atelier.py -- --export
```

Acrescente --verify depois de --export para comparar as 22 partes com a exportação atual sem escrever o binário. O exportador valida a ordem dos triângulos, cores e limites de deslocamento dos dedos antes de gravar.

ALeft e AOpen, assim como BLeft e BOpen, precisam manter a mesma ordem de vértices e triângulos. Edite as posições em modo de edição. A animação usa as posições e normais abertas nos canais UV4 e UV5 das mãos esquerdas. As mãos abertas na bancada são alvos de animação.

O comando no cabeçalho de punhos.py reconstrói Aurora.blend a partir de Poente.blend e sobrescreve a versão editável e a exportação. Use-o somente para regenerar o modelo original desta etapa.

# Atelier | Maré dos Sinos 1.19

O arquivo editável da 1.19 é `Poente.blend`. A base da 1.10 fica em `Atelier.blend`. Para exportar edições manuais no modelo atual, salve o arquivo e execute o comando a partir da raiz do projeto.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.1\blender.exe' -b ArtSource/Poente.blend --python-exit-code 1 --python ArtSource/atelier.py -- --export
```

Para reconstruir as malhas a partir da base antiga, guarde as edições manuais de Poente.blend e de Atelier.bytes. O comando abaixo substitui ambos. O número 16 seleciona a última etapa de escultura. As etapas seguintes são feitas na Unity.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.1\blender.exe' -b ArtSource/Atelier.blend --python-exit-code 1 --python ArtSource/poente.py -- --export 16
```

## Base anterior

Abra Atelier.blend no Blender 5.1. As coleções Viajante e Mestra contêm peças em coordenadas locais. O arquivo é uma bancada para editar as malhas. A montagem dos membros, os pesos do tronco, a animação e os acessórios complementares ficam na Unity.

Para atualizar o jogo depois de editar a geometria e salvar o arquivo, execute no PowerShell a partir da raiz do projeto Unity.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.1\blender.exe' -b ArtSource/Atelier.blend --python-exit-code 1 --python ArtSource/atelier.py -- --export
```

A exportação escreve Assets/Resources/Atelier.bytes. Mantenha a propriedade personalizada part e edite os vértices em modo de edição. Posição, escala e rotação do objeto na bancada não entram na exportação. As cores usam a cor de exibição do primeiro material de cada objeto. O nome de material 252032 identifica as áreas que mudam de cor conforme a fase. O atributo blush controla o tom das bochechas.

O script sem a opção --export recria o modelo base e substitui o arquivo editável. Guarde uma cópia das edições antes de regenerar. Para preparar outra versão do Windows, use o menu Maré dos Sinos da Unity.

O arquivo binário contém a quantidade de partes em uint32 e, para cada parte, um nome ASCII com comprimento de um byte, contagens uint32 de vértices e índices, posições e normais com três floats de 32 bits cada, cor RGBA de quatro bytes por vértice e os índices uint32 dos triângulos. Os dados estão em little-endian. Atelier.cs carrega esses dados e faz a ligação com os ossos.
