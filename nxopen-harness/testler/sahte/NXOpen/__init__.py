"""Sahte NXOpen: gerçek NX değildir. Yalnız betiğin hangi sırayla ne istediğini ve basit hacmi izler.

Bilinmeyen ada AttributeError verir; böylece uydurma ad testte de düşer.
"""
import math
from types import SimpleNamespace


class NXException(Exception):
    pass


class Point3d:
    def __init__(self, x, y, z): self.X, self.Y, self.Z = x, y, z


class Vector3d(Point3d):
    pass


class Part:
    class Units: Millimeters = "mm"


class Govde:
    def __init__(self, o, boy): self.o, self.boy, self.delikler = o, boy, []

    def hacim(self):
        return self.boy[0] * self.boy[1] * self.boy[2] - sum(math.pi * c * c / 4 * h for _, _, c, h in self.delikler)


class _Builder:
    def __init__(self, defter): self._d = defter; defter.acik += 1

    def Destroy(self): self._d.acik -= 1


class _Blok(_Builder):
    def SetOriginAndLengths(self, o, u, g, k):
        if not all(isinstance(x, str) for x in (u, g, k)): raise TypeError("Uzunluklar metin olmalı")
        self.g = Govde(o, (float(u), float(g), float(k)))

    def CommitFeature(self): return SimpleNamespace(GetBodies=lambda: [self.g])


class _Silindir(_Builder):
    def __init__(self, d):
        super().__init__(d)
        self.Origin = self.Direction = None
        self.Diameter, self.Height = SimpleNamespace(RightHandSide="0"), SimpleNamespace(RightHandSide="0")
        self.BooleanOption = SimpleNamespace(Type=None, SetTargetBodies=self._hedef)

    def _hedef(self, g): self.g = g[0]

    def CommitFeature(self):
        c, h, o = float(self.Diameter.RightHandSide), float(self.Height.RightHandSide), self.Origin
        if self.BooleanOption.Type != "cikar": raise NXException("Boolean türü seçilmedi")
        if not (c / 2 <= o.X <= self.g.boy[0] - c / 2 and c / 2 <= o.Y <= self.g.boy[1] - c / 2): raise NXException("Delik gövdenin dışında")
        self.g.delikler.append((o.X, o.Y, c, h))
        return SimpleNamespace(GetBodies=lambda: [self.g])


class SahteParca:
    def __init__(self):
        self.acik, self.kir = 0, None
        self.Features = SimpleNamespace(CreateBlockFeatureBuilder=lambda _: _Blok(self), CreateCylinderBuilder=self._silindir)
        self.UnitCollection = SimpleNamespace(GetBase=lambda ad: ad)
        self.MeasureManager = SimpleNamespace(NewMassProperties=lambda b, d, g: SimpleNamespace(Volume=g[0].hacim()))

    def _silindir(self, _):
        if self.kir: raise NXException(self.kir)
        return _Silindir(self)


OTURUM = SimpleNamespace(Parts=SimpleNamespace(Work=None, NewDisplay=None), satirlar=[])
OTURUM.ListingWindow = SimpleNamespace(Open=lambda: None, WriteLine=OTURUM.satirlar.append)


class Session:
    @staticmethod
    def GetSession(): return OTURUM
