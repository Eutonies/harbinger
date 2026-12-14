global using Harbinger.SVG.Model;
global using System.Numerics;

global using SpaCom = Harbinger.SVG.Model.Commands.PathCommand;
global using SpaComClose = Harbinger.SVG.Model.Commands.ClosePathCommand;


global using EcoSpec = Harbinger.SVG.Export.Model.Css.HarbingerCssSpecEco;
global using EcoUnit = Harbinger.SVG.Export.Model.Css.HarbingerCssUnitTypeEco;
global using EcoPos = Harbinger.SVG.Export.Model.Css.HarbingerCssPositionEco;
global using EcoFontSize = Harbinger.SVG.Export.Model.Css.HarbingerCssFontSizeEco;
global using EcoLength = Harbinger.SVG.Export.Model.Css.HarbingerCssLengthEco;


global using EmoXY = Harbinger.SVG.Export.Model.HarbingerSvgCoordinateEmo;
global using EmoXYDec = Harbinger.SVG.Export.Model.HarbingerSvgCoordinateDecimalEmo;
global using EmoXYLong = Harbinger.SVG.Export.Model.HarbingerSvgCoordinateLongEmo;

global using EmoElem = Harbinger.SVG.Export.Model.Elements.HarbingerSvgElementBaseEmo;
global using EmoElemCont = Harbinger.SVG.Export.Model.Elements.HarbingerSvgElementContentEmo;
global using EmoSvg = Harbinger.SVG.Export.Model.Elements.HarbingerSvgEmo;
global using EmoVP = Harbinger.SVG.Export.Model.HarbingerSvgViewPortEmo;
global using EmoVPDec = Harbinger.SVG.Export.Model.HarbingerSvgViewPortEmoDecimal;
global using EmoVPLong = Harbinger.SVG.Export.Model.HarbingerSvgViewPortEmoLong;


global using Att = Harbinger.SVG.Export.Model.Attributes.IHarbingerSvgElementAttributeEmo;
global using AttBase = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementAttributeBaseEmo;
global using AttString = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementStringAttributeEmo;
global using AtvString = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementStringValuedAttributeEmo;
global using AttBool = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementBoolAttributeEmo;
global using AtvBool = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementBoolValuedAttributeEmo;
global using AttInt = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementIntegerAttributeEmo;
global using AtvInt = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementIntegerValuedAttributeEmo;
global using AttDec = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementDecimalAttributeEmo;
global using AtvDec = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementDecimalValuedAttributeEmo;
global using AttStyle = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementStyleAttributeEmo;
global using AtvStyle = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementStyleValuedAttributeEmo;
global using Atv = Harbinger.SVG.Export.Model.Attributes.IHarbingerSvgElementValuedAttributeEmo;
global using Atts = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementAttributeEmos;
global using AttCommon = Harbinger.SVG.Export.Model.Attributes.HarbingerSvgElementCommonAttributesEmo;


global using EmoRef = Harbinger.SVG.Export.Model.HarbingerSvgReferenceEmo;
global using EmoPath = Harbinger.SVG.Export.Model.Elements.HarbingerSvgPathEmo;
global using EmoTextPath = Harbinger.SVG.Export.Model.Elements.HarbingerSvgTextPathEmo;
global using EmoText = Harbinger.SVG.Export.Model.Elements.HarbingerSvgTextEmo;
global using EmoGroup = Harbinger.SVG.Export.Model.Elements.HarbingerSvgGroupEmo;
global using EmoTextPathPath = Harbinger.SVG.Export.Model.Elements.HarbingerSvgTextPathPathEmo;

global using Emb = Harbinger.SVG.Export.Model.Builder.IHarbingerSvgElementBuilder;
global using EmbSvg = Harbinger.SVG.Export.Model.Builder.HarbingerSvgBuilder;
global using EmbGroup = Harbinger.SVG.Export.Model.Builder.HarbingerSvgGroupBuilder;
global using EmbPath = Harbinger.SVG.Export.Model.Builder.HarbingerSvgPathBuilder;
global using EmbText = Harbinger.SVG.Export.Model.Builder.HarbingerSvgTextBuilder;
global using EmbTextPath = Harbinger.SVG.Export.Model.Builder.HarbingerSvgTextPathBuilder;

global using Emc = Harbinger.SVG.Export.Model.Builder.HarbingerSvgBuilderContext;
global using EmcField = Harbinger.SVG.Export.Model.Builder.HarbingerSvgBuilderContextField;
global using EmcFields = Harbinger.SVG.Export.Model.Builder.HarbingerSvgBuilderContextFields;

global using Pco = Harbinger.SVG.Export.Model.PathCommand.IHarbingerSvgPco;
global using Pcos = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgPcos;

global using PcoTyp = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgTypePco;

global using PcoCont = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgControlPointsPco;
global using PcoContContiCub = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgContinuingCubicControlPointsPco;
global using PcoContContiQuad = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgContinuingQuadraticControlPointsPco;
global using PcoContCub = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgCubicControlPointsPco;
global using PcoContQuad = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgQuadraticControlPointsPco;

global using PcoBase = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgBasePco;
global using PcoArc = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgArchPco;
global using PcoArcAbs = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgArchAbsPco;
global using PcoArcRel = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgArchRelPco;
global using PcoBezCubLike = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgCubicBezierLikePco;
global using PcoBezCub = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgCubicBezierPco;
global using PcoBezCubAbs = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgCubicBezierAbsPco;
global using PcoBezCubRel = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgCubicBezierRelPco;
global using PcoBezCubCont = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgContinuedCubicBezierPco;
global using PcoBezCubContAbs = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgContinuedCubicBezierAbsPco;
global using PcoBezCubContRel = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgContinuedCubicBezierRelPco;
global using PcoBezQuadLike = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgQuadraticBezierLikePco;
global using PcoBezQuad = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgQuadraticBezierPco;
global using PcoBezQuadAbs = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgQuadraticBezierAbsPco;
global using PcoBezQuadRel = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgQuadraticBezierRelPco;
global using PcoBezQuadCont = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgContinuedQuadraticBezierPco;
global using PcoBezQuadContAbs = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgContinuedQuadraticBezierAbsPco;
global using PcoBezQuadContRel = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgContinuedQuadraticBezierRelPco;
global using PcoClose = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgClosePco;
global using PcoLine = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgLinePco;
global using PcoLineAbs = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgLineAbsPco;
global using PcoLineRel = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgLineRelPco;
global using PcoMove = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgMovePco;
global using PcoMoveAbs = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgMoveAbsEco;
global using PcoMoveRel = Harbinger.SVG.Export.Model.PathCommand.HarbingerSvgMoveRelEco;

global using IPcbStat = Harbinger.SVG.Export.Model.PathCommand.Exporter.IHarbingerSvgPathCommanderState;
global using IPcbStatAct = Harbinger.SVG.Export.Model.PathCommand.Exporter.IHarbingerSvgPathCommanderActiveState;
global using PcbStat = Harbinger.SVG.Export.Model.PathCommand.Exporter.HarbingerSvgPathCommanderState;
global using PcbStatEnd = Harbinger.SVG.Export.Model.PathCommand.Exporter.HarbingerSvgPathCommanderEndState;
global using PcbStatCub = Harbinger.SVG.Export.Model.PathCommand.Exporter.HarbingerSvgPathCommanderStateLastCubic;
global using IPcbStatCub = Harbinger.SVG.Export.Model.PathCommand.Exporter.IHarbingerSvgPathCommanderCubicContinuingState;
global using PcbStatQuad = Harbinger.SVG.Export.Model.PathCommand.Exporter.HarbingerSvgPathCommanderStateLastQuadratic;
global using IPcbStatQuad = Harbinger.SVG.Export.Model.PathCommand.Exporter.IHarbingerSvgPathCommanderQuadraticContinuingState;
global using IPcbStatEnd = Harbinger.SVG.Export.Model.PathCommand.Exporter.IHarbingerSvgPathCommanderStateEnd;
global using PcbStats = Harbinger.SVG.Export.Model.PathCommand.Exporter.HarbingerSvgPathCommanderStates;


global using Expers = Harbinger.SVG.Export.Model.Exporter.HarbingerSvgExporters;
global using ExperString = Harbinger.SVG.Export.Model.Exporter.HarbingerSvgWritingExporter;
