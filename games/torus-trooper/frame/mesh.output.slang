Texture2D<float4> scene;
struct Output { float4 position : SV_Position; };
[shader("vertex")]
Output vs_main(uint index : LUB_VERTEX_ID) {
    Output output;
    output.position = float4(index == 2 ? 3 : -1, index == 1 ? 3 : -1, 0, 1);
    return output;
}
[shader("fragment")]
float4 fs_main(Output input) : SV_Target {
    return float4(scene.Load(int3(int2(input.position.xy), 0)).rgb, 1);
}
