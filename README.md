# Problème Scientifique S4

## Description

Ce projet est une application C# permettant de manipuler et traiter des images au format BMP. Il offre diverses fonctionnalités de traitement d'image telles que l'agrandissement, la conversion en niveaux de gris, la rotation, et la création d'images.

## Fonctionnalités

- **Lecture d'images BMP** : Chargement et parsing des fichiers BMP
- **Manipulation de pixels** : Création et gestion d'une matrice de pixels
- **Agrandissement d'images** : Agrandissement d'images par un coefficient donné
- **Conversion en niveaux de gris** : Transformation d'images colorées en niveaux de gris
- **Rotation d'images** : Rotation d'images selon un angle spécifié
- **Création d'images** : Génération de nouvelles images BMP

## Structure du projet

```
ProblèmeScientifiqueS4/
├── Properties/
│   ├── Program.cs          # Point d'entrée principal
│   ├── MyImage.cs          # Classe principale pour la manipulation d'images
│   └── Pixel.cs            # Classe représentant un pixel RGB
├── bin/
│   └── Debug/              # Fichiers de sortie compilés
└── ProblèmeScientifiqueS4.csproj
```

## Classes principales

### MyImage
Classe principale pour la manipulation d'images BMP. Elle gère :
- La lecture et l'écriture de fichiers BMP
- La conversion entre formats endian et entiers
- La création et la sauvegarde de matrices de pixels
- Les transformations d'images (agrandissement, rotation, niveaux de gris)

### Pixel
Classe représentant un pixel avec ses composantes RGB (rouge, vert, bleu).

## Prérequis

- .NET Framework 4.7.2 ou supérieur
- Visual Studio ou un environnement de développement C#
- System.Drawing (inclus dans .NET Framework)

## Utilisation

1. Compilez le projet avec Visual Studio ou via la ligne de commande
2. Placez une image BMP (nommée `lena.bmp`) dans le répertoire de sortie
3. Exécutez le programme pour traiter l'image

### Exemple de code

```csharp
byte[] nouvelleimage = File.ReadAllBytes(@"lena.bmp");
MyImage image = new MyImage(nouvelleimage);
image.Aggrandir(4);
image.CreerMatricePixels();
image.SauvegardePixels();
image.From_Image_To_File(1);
```

## Format BMP

Le projet travaille avec des images BMP 24 bits non compressées. Le format BMP est géré manuellement avec :
- En-tête de fichier (14 octets)
- En-tête DIB (40 octets)
- Données de pixels (format BGR)

## Auteur

Mehdi Saadi

## Licence

Ce projet est un projet académique réalisé dans le cadre du S4.
