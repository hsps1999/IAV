using UnityEngine;

public class Block
{
    enum Cubeside
    {
        BOTTOM, TOP, LEFT, RIGHT, FRONT, BACK
    }

    public enum BlockType
    {
        GRASS, DIRT, STONE, SAND, COAL, DIAMOND, EMERALD, GOLD, PUMPKIN, PK1, PK2, WOOD, W1, LEAVES, AIR
    }

    Material material;
    BlockType bType;
    Chunk owner;
    Vector3 pos;
    bool isSolid;

    static Vector2 GrassSide_LBC = new Vector2(3f, 15f) / 16;
    static Vector2 GrassTop_LBC = new Vector2(14f, 14f) / 16;
    static Vector2 Dirt_LBC = new Vector2(2f, 15f) / 16;
    static Vector2 Stone_LBC = new Vector2(0f, 14f) / 16;
    //static Vector2 Sand_LBC = new Vector2(2f, 14f)/16;
    static Vector2 Sugar_LBC = new Vector2(9f, 11f) / 16;
    static Vector2 Diamond_LBC = new Vector2(2f, 12f) / 16;
    static Vector2 Coal_LBC = new Vector2(2f, 13f) / 16;
    static Vector2 Emerald_LBC = new Vector2(6f, 12f) / 16;
    // Gold blocks
    static Vector2 Gold_LBC = new Vector2(7f, 14f) / 16;
    static Vector2 PumpkinSide_LBC = new Vector2(6f, 8f) / 16;
    static Vector2 PumpkinTop_LBC = new Vector2(6f, 9f) / 16;
    static Vector2 PumpkinFront_LBC = new Vector2(7f, 8f) / 16;

    static Vector2 WoodSide_LBC = new Vector2(4f, 14f) / 16;
    static Vector2 WoodTop_LBC = new Vector2(5f, 14f) / 16;

    static Vector2 Leaves_LBC = new Vector2(1f, 6f) / 16;

    Vector2[,] blockUVs = {
    /*0. GRASS TOP*/      { GrassTop_LBC, GrassTop_LBC+new Vector2(1f,0f)/16,
                            GrassTop_LBC+new Vector2(0f,1f)/16, GrassTop_LBC+new Vector2(1f,1f)/16
                          },
    /*1. GRASS SIDE*/     { GrassSide_LBC, GrassSide_LBC+new Vector2(1f,0f)/16,
                            GrassSide_LBC+new Vector2(0f,1f)/16, GrassSide_LBC+new Vector2(1f,1f)/16
                          },
    /*2. DIRT*/           { Dirt_LBC, Dirt_LBC+new Vector2(1f,0f)/16,
                            Dirt_LBC+new Vector2(0f,1f)/16, Dirt_LBC+new Vector2(1f,1f)/16
                          },
    /*3. STONE*/          { Stone_LBC, Stone_LBC+new Vector2(1f,0f)/16,
                            Stone_LBC+new Vector2(0f,1f)/16, Stone_LBC+new Vector2(1f,1f)/16
                          },
    /*4. SUGAR*/          { Sugar_LBC, Sugar_LBC+new Vector2(1f,0f)/16,
                            Sugar_LBC+new Vector2(0f,1f)/16, Sugar_LBC+new Vector2(1f,1f)/16
                          },
    /*5. COAL*/           { Coal_LBC, Coal_LBC+new Vector2(1f,0f)/16,
                            Coal_LBC+new Vector2(0f,1f)/16, Coal_LBC+new Vector2(1f,1f)/16
                          },
    /*6. DIAMOND*/        { Diamond_LBC, Diamond_LBC+new Vector2(1f,0f)/16,
                            Diamond_LBC+new Vector2(0f,1f)/16, Diamond_LBC+new Vector2(1f,1f)/16
                          },
    /*7. EMERALD*/        { Emerald_LBC, Emerald_LBC+new Vector2(1f,0f)/16,
                           Emerald_LBC+new Vector2(0f,1f)/16, Emerald_LBC+new Vector2(1f,1f)/16
                          },
    /*8. PIE*/            { Gold_LBC, Gold_LBC+new Vector2(1f,0f)/16,
                            Gold_LBC+new Vector2(0f,1f)/16, Gold_LBC+new Vector2(1f,1f)/16
                          },
    /*9. PUMPKIN SIDE*/   { PumpkinSide_LBC, PumpkinSide_LBC+new Vector2(1f,0f)/16,
                            PumpkinSide_LBC+new Vector2(0f,1f)/16, PumpkinSide_LBC+new Vector2(1f,1f)/16
                          },
    /*10. PUMPKIN TOP*/    { PumpkinTop_LBC, PumpkinTop_LBC+new Vector2(1f,0f)/16,
                            PumpkinTop_LBC+new Vector2(0f,1f)/16, PumpkinTop_LBC+new Vector2(1f,1f)/16
                          },
    /*11. PUMPKIN FRONT*/ { PumpkinFront_LBC, PumpkinFront_LBC+new Vector2(1f,0f)/16,
                            PumpkinFront_LBC+new Vector2(0f,1f)/16, PumpkinFront_LBC+new Vector2(1f,1f)/16
                          },
    /*12. WOOD SIDE*/      { WoodSide_LBC, WoodSide_LBC+new Vector2(1f,0f)/16,
                            WoodSide_LBC+new Vector2(0f,1f)/16, WoodSide_LBC+new Vector2(1f,1f)/16
                          },
    /*13. WOOD TOP*/      { WoodTop_LBC, WoodTop_LBC+new Vector2(1f,0f)/16,
                            WoodTop_LBC+new Vector2(0f,1f)/16, WoodTop_LBC+new Vector2(1f,1f)/16
                          },
    /*14. LEAVES*/        { Leaves_LBC, Leaves_LBC+new Vector2(1f,0f)/16,
                            Leaves_LBC+new Vector2(0f,1f)/16, Leaves_LBC+new Vector2(1f,1f)/16
                          }
    };


    public Block(BlockType bType, Vector3 pos, Chunk owner, Material material)
    {
        this.pos = pos;
        this.owner = owner;
        this.material = material;
        SetType(bType);
    }

    public void SetType(BlockType bType)
    {
        this.bType = bType;
        if (bType == BlockType.AIR)
            isSolid = false;
        else
            isSolid = true;
    }

    public BlockType getBlocktype()
    {
        return this.bType;
    }


    void CreateQuad(Cubeside side)
    {
        Mesh mesh = new Mesh();

        Vector3 v0 = new Vector3(-0.5f, -0.5f, 0.5f);
        Vector3 v1 = new Vector3(0.5f, -0.5f, 0.5f);
        Vector3 v2 = new Vector3(0.5f, -0.5f, -0.5f);
        Vector3 v3 = new Vector3(-0.5f, -0.5f, -0.5f);
        Vector3 v4 = new Vector3(-0.5f, 0.5f, 0.5f);
        Vector3 v5 = new Vector3(0.5f, 0.5f, 0.5f);
        Vector3 v6 = new Vector3(0.5f, 0.5f, -0.5f);
        Vector3 v7 = new Vector3(-0.5f, 0.5f, -0.5f);

        Vector2 uv00 = new Vector2(0f, 0f);
        Vector2 uv01 = new Vector2(0f, 1f);
        Vector2 uv10 = new Vector2(1f, 0f);
        Vector2 uv11 = new Vector2(1f, 1f);


        if (bType == BlockType.GRASS && side == Cubeside.TOP)
        {
            uv00 = blockUVs[0, 0];
            uv10 = blockUVs[0, 1];
            uv01 = blockUVs[0, 2];
            uv11 = blockUVs[0, 3];
        }
        else if (bType == BlockType.GRASS && side == Cubeside.BOTTOM)
        {
            uv00 = blockUVs[2, 0];
            uv10 = blockUVs[2, 1];
            uv01 = blockUVs[2, 2];
            uv11 = blockUVs[2, 3];
        }
        else if (bType == BlockType.PUMPKIN && side == Cubeside.TOP)
        {
            uv00 = blockUVs[10, 0];
            uv10 = blockUVs[10, 1];
            uv01 = blockUVs[10, 2];
            uv11 = blockUVs[10, 3];
        }
        else if (bType == BlockType.PUMPKIN && side == Cubeside.BOTTOM)
        {
            uv00 = blockUVs[10, 0];
            uv10 = blockUVs[10, 1];
            uv01 = blockUVs[10, 2];
            uv11 = blockUVs[10, 3];
        }
        else if (bType == BlockType.PUMPKIN && side == Cubeside.FRONT)
        {
            uv00 = blockUVs[11, 0];
            uv10 = blockUVs[11, 1];
            uv01 = blockUVs[11, 2];
            uv11 = blockUVs[11, 3];
        }
        else if (bType == BlockType.WOOD && side == Cubeside.TOP || bType == BlockType.WOOD && side == Cubeside.BOTTOM)
        {
            uv00 = blockUVs[13, 0];
            uv10 = blockUVs[13, 1];
            uv01 = blockUVs[13, 2];
            uv11 = blockUVs[13, 3];
        }
        else
        {
            uv00 = blockUVs[(int)(bType + 1), 0];
            uv10 = blockUVs[(int)(bType + 1), 1];
            uv01 = blockUVs[(int)(bType + 1), 2];
            uv11 = blockUVs[(int)(bType + 1), 3];
        }

        Vector3[] vertices = new Vector3[4];
        Vector3[] normals = new Vector3[4];
        int[] triangles = new int[6];
        Vector2[] uv = new Vector2[4];

        switch (side)
        {
            case Cubeside.FRONT:
                vertices = new Vector3[] { v4, v5, v1, v0 };
                normals = new Vector3[] { Vector3.forward, Vector3.forward,
                                          Vector3.forward, Vector3.forward };
                break;
            case Cubeside.BOTTOM:
                vertices = new Vector3[] { v0, v1, v2, v3 };
                normals = new Vector3[] {Vector3.down, Vector3.down ,
                                        Vector3.down, Vector3.down};
                break;
            case Cubeside.TOP:
                vertices = new Vector3[] { v7, v6, v5, v4 };
                normals = new Vector3[] {Vector3.up, Vector3.up ,
                                        Vector3.up, Vector3.up};
                break;
            case Cubeside.LEFT:
                vertices = new Vector3[] { v7, v4, v0, v3 };
                normals = new Vector3[] {Vector3.left, Vector3.left ,
                                        Vector3.left, Vector3.left};
                break;
            case Cubeside.RIGHT:
                vertices = new Vector3[] { v5, v6, v2, v1 };
                normals = new Vector3[] {Vector3.right, Vector3.right ,
                                        Vector3.right, Vector3.right};
                break;
            case Cubeside.BACK:
                vertices = new Vector3[] { v6, v7, v3, v2 };
                normals = new Vector3[] {Vector3.back, Vector3.back ,
                                        Vector3.back, Vector3.back};
                break;
        }
        triangles = new int[] { 3, 1, 0, 3, 2, 1 };
        uv = new Vector2[] { uv11, uv01, uv00, uv10 };

        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.triangles = triangles;
        mesh.uv = uv;

        mesh.RecalculateBounds();

        GameObject quad = new GameObject("quad");
        quad.transform.position = this.pos;
        quad.transform.parent = owner.goChunk.transform;

        MeshFilter mf = quad.AddComponent<MeshFilter>();
        mf.mesh = mesh;
    }


    int ConvertToLocalIndex(int i)
    {
        if (i == -1)
            return World.chunkSize - 1;
        if (i == World.chunkSize)
            return 0;
        return i;
    }


    bool HasSolidNeighbour(int x, int y, int z)
    {
        Block[,,] chunkdata;
        if (x < 0 || x >= World.chunkSize || y < 0 || y >= World.chunkSize || z < 0 || z >= World.chunkSize)
        {
            Vector3 neighChunkPos = owner.goChunk.transform.position + new Vector3((x - (int)pos.x) * World.chunkSize,
                                                                                   (y - (int)pos.y) * World.chunkSize,
                                                                                   (z - (int)pos.z)) * World.chunkSize;
            string chunkName = World.CreateChunkName(neighChunkPos);

            x = ConvertToLocalIndex(x);
            y = ConvertToLocalIndex(y);
            z = ConvertToLocalIndex(z);

            Chunk chunkNeigh;
            if (World.chunkDict.TryGetValue(chunkName, out chunkNeigh))
            {
                chunkdata = chunkNeigh.chunkdata;
            }
            else
            {
                return false;
            }
        }
        else
        {
            chunkdata = owner.chunkdata;
        }
        try
        {
            return chunkdata[x, y, z].isSolid;
        }
        catch (System.IndexOutOfRangeException ex)
        {

        }
        return false;

    }


    public void Draw()
    {
        if (bType == BlockType.AIR)
            return;
        if (!HasSolidNeighbour((int)pos.x - 1, (int)pos.y, (int)pos.z))
            CreateQuad(Cubeside.LEFT);
        if (!HasSolidNeighbour((int)pos.x + 1, (int)pos.y, (int)pos.z))
            CreateQuad(Cubeside.RIGHT);
        if (!HasSolidNeighbour((int)pos.x, (int)pos.y - 1, (int)pos.z))
            CreateQuad(Cubeside.BOTTOM);
        if (!HasSolidNeighbour((int)pos.x, (int)pos.y + 1, (int)pos.z))
            CreateQuad(Cubeside.TOP);
        if (!HasSolidNeighbour((int)pos.x, (int)pos.y, (int)pos.z - 1))
            CreateQuad(Cubeside.BACK);
        if (!HasSolidNeighbour((int)pos.x, (int)pos.y, (int)pos.z + 1))
            CreateQuad(Cubeside.FRONT);
    }
}