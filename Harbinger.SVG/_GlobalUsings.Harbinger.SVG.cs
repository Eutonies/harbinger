global using Harbinger.SVG.Model;
global using System.Numerics;

global using SpaCom = Harbinger.SVG.Model.Commands.PathCommand;
global using SpaComClose = Harbinger.SVG.Model.Commands.ClosePathCommand;

global using EcoSpec = Harbinger.SVG.Export.Model.Css.HarbingerCssSpecEco;
global using EcoVal = Harbinger.SVG.Export.Model.Css.HarbingerCssValueEco;
global using EcoValUnit = Harbinger.SVG.Export.Model.Css.HarbingerCssUnitValueEmo;
global using EcoUnit = Harbinger.SVG.Export.Model.Css.HarbingerCssUnitTypeEco;

global using EmoXY = Harbinger.SVG.Export.Model.HarbingerSvgCoordinateEmo;
global using EmoXYDec = Harbinger.SVG.Export.Model.HarbingerSvgCoordinateDecimalEmo;
global using EmoXYLong = Harbinger.SVG.Export.Model.HarbingerSvgCoordinateLongEmo;
global using EmoElem = Harbinger.SVG.Export.Model.HarbingerSvgElementBaseEmo;
global using EmoAttr = Harbinger.SVG.Export.Model.HarbingerSvgAttributeBaseEmo;
global using EmoSvg = Harbinger.SVG.Export.Model.HarbingerSvgEmo;
global using EmoRef = Harbinger.SVG.Export.Model.HarbingerSvgReferenceEmo;
global using EmoRefPath = Harbinger.SVG.Export.Model.HarbingerSvgReferenceEmo<Harbinger.SVG.Export.Model.HarbingerSvgPathElementEmo>;
global using EmoPath = Harbinger.SVG.Export.Model.HarbingerSvgPathElementEmo;
global using EmoTextPath = Harbinger.SVG.Export.Model.HarbingerSvgTextPathElementEmo;
global using EmoTextPathPath = Harbinger.SVG.Export.Model.HarbingerSvgTextPathPathEmo;

global using Expers = Harbinger.SVG.Export.HarbingerSvgExporters;
global using ExperString = Harbinger.SVG.Export.HarbingerSvgWritingExporter;
