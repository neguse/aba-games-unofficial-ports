// Copyright 2003 Kenta Cho. All rights reserved.
using Lub;

interface LuminousActor : Actor
{
    void drawLuminous(List<float> model, List<float> tint, Blend? blend, Mesh target = null);
}
