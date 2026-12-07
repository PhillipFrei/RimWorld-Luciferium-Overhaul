from pathlib import Path
import xml.etree.ElementTree as E
import struct
r=Path(__file__).resolve().parents[1]
expected={'Psycast':{'Luciferium':1,'ArchiteCapsule':1,'PsychicAmplifier':2},'Defense':{'Luciferium':1,'ArchiteCapsule':1,'ArchotechLeg':2,'ArchotechEye':1},'Work':{'Luciferium':1,'ArchiteCapsule':1,'ArchotechArm':2,'ArchotechEye':1}}
for kind,amounts in expected.items():
 req='Ludeon.RimWorld.Biotech'+(',Ludeon.RimWorld.Royalty' if kind=='Psycast' else '')
 for folder,tag,prefix in [('RecipeDefs','RecipeDef','LO_MakeLuzitech'),('ThingDefs','ThingDef','LO_Luzitech'),('HediffDefs','HediffDef','LO_Luzitech')]:
  all=E.parse(r/'Defs'/folder/'LO_Luzitech.xml').getroot().findall(tag)
  assert len(all)==3
  node=next(x for x in all if x.findtext('defName')==prefix+kind)
  assert node.get('MayRequire')==req
  if tag=='RecipeDef':
   assert {i.findtext('filter/thingDefs/li'):int(i.findtext('count')) for i in node.findall('ingredients/li')}==amounts
   assert set(i.text for i in node.findall('fixedIngredientFilter/thingDefs/li'))==set(amounts)
   assert node.findtext('products/LO_Luzitech'+kind)=='1'
  if tag=='ThingDef':
   comp=node.find('comps/li');assert comp.findtext('chemical')=='Luciferium' and comp.findtext('needLevelOffset')=='0.9' and comp.findtext('addictiveness')=='1'
   assert node.findtext('ingestible/outcomeDoers/li/hediffDef')=='LuciferiumHigh'
   texture=r/'Textures'/(node.findtext('graphicData/texPath')+'.png')
   data=texture.read_bytes();assert data[:8]==b'\x89PNG\r\n\x1a\n' and struct.unpack('>II',data[16:24])==(128,128)
about=E.parse(r/'About/About.xml').getroot()
assert about.findtext('packageId')=='local.luciferiumoverhaul'
assert [n.text for n in about.findall('supportedVersions/li')]==['1.6','1.7']
assert not list(r.rglob('PublishedFileId.txt')), 'Workshop identity belongs only in the user-specific install package'
print('PASS: exact Luzitech recipes, shared dependency, DLC guards, textures, package ID and 1.6/1.7 metadata')
