using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chunk
{

    public Block[,,] chunkdata;
    public GameObject goChunk;
    Material material;
    public enum ChunkStatus { DRAW, DONE };
    public ChunkStatus status;

    public Chunk(Vector3 pos, Material material)
    {
        goChunk = new GameObject(World.CreateChunkName(pos));
        goChunk.transform.position = pos;
        this.material = material;
        BuildChunk();
    }

    void BuildChunk()
    {
        //Debug.Log("Starting Build");
        chunkdata = new Block[World.chunkSize, World.chunkSize, World.chunkSize];
        int max = 0;
        for (int y = 0; y < World.chunkSize; y++)
        {
            for (int z = 0; z < World.chunkSize; z++)
            {
                for (int x = 0; x < World.chunkSize; x++)
                {
                    Vector3 pos = new Vector3(x, y, z);
                    int worldX = (int)goChunk.transform.position.x + x;
                    int worldY = (int)goChunk.transform.position.y + y;
                    int worldZ = (int)goChunk.transform.position.z + z;
                    float h = Utils.GenerateHeight(worldX, worldZ);
                    int hstone = Utils.GenerateStoneHeight(worldX, worldZ);

                    // Grapher.Log(Utils.fBM3D(worldX, worldY, worldZ, 1, 0.5f), "noise3D", Color.yellow);
                    if (worldY <= hstone)
                    {
                        if (Utils.fBM3D(worldX, worldY, worldZ, 1, 0.5f) < 0.6f)
                        {
                            if (Random.value < 0.01f)
                            {
                                float prob = Random.value;
                                if (prob < 0.2)
                                {
                                    chunkdata[x, y, z] = new Block(Block.BlockType.DIAMOND, pos, this, material);
                                }
                                else if (prob >= 0.2 && prob < 0.5)
                                {
                                    chunkdata[x, y, z] = new Block(Block.BlockType.EMERALD, pos, this, material);
                                }
                                else
                                {
                                    chunkdata[x, y, z] = new Block(Block.BlockType.COAL, pos, this, material);
                                }
                            }
                            else
                            {
                                chunkdata[x, y, z] = new Block(Block.BlockType.STONE, pos, this, material);
                            }
                        }
                        else
                            chunkdata[x, y, z] = new Block(Block.BlockType.AIR, pos, this, material);
                    }
                    /*
                    else if (worldY == h + 1 && y<World.chunkSize-6 && Random.value < 0.01f)
                    {
                        chunkdata[x, y, z] = new Block(Block.BlockType.SAND, pos, this, material);
                        max++;
                    }
                    else if(y>1 && chunkdata[x, y - 1, z].getBlocktype().Equals(Block.BlockType.SAND) && max<3)
                    {
                        chunkdata[x, y, z] = new Block(Block.BlockType.SAND, pos, this, material);
                        max++;
                    }
                    */
                    else if (worldY == h + 1 && Random.value < 0.05f)
                    {
                        float prob = Random.value;
                        if (prob < 0.9)
                            chunkdata[x, y, z] = new Block(Block.BlockType.PUMPKIN, pos, this, material);
                        else
                            chunkdata[x, y, z] = new Block(Block.BlockType.GOLD, pos, this, material);
                    }
                    else if (worldY == h)
                    {
                        chunkdata[x, y, z] = new Block(Block.BlockType.GRASS, pos, this, material);
                    }
                    else if (worldY < h)
                        chunkdata[x, y, z] = new Block(Block.BlockType.DIRT, pos, this, material);
                    else
                        chunkdata[x, y, z] = new Block(Block.BlockType.AIR, pos, this, material);

                }
            }
        }
        GenerateTrees();
        status = ChunkStatus.DRAW;
    }
    void GenerateTrees()
    {
        for (int z = 0; z < World.chunkSize; z++)
        {
            for (int y = 0; y < World.chunkSize; y++)
            {
                for (int x = 0; x < World.chunkSize; x++)
                {
                    Vector3 pos = new Vector3(x, y, z);
                    int worldX = (int)goChunk.transform.position.x + x;
                    int worldY = (int)goChunk.transform.position.y + y;
                    int worldZ = (int)goChunk.transform.position.z + z;
                    float h = Utils.GenerateHeight(worldX, worldZ);

                    if (worldY == h + 1 && Random.value < 0.005f)
                    {
                        float prob = Random.value;
                        if (prob < 0.1)
                            chunkdata[x, y, z] = new Block(Block.BlockType.PUMPKIN, pos, this, material);
                        else if (prob >= 0.1 && prob <= 0.8)
                            GenerateTree(pos);
                        else
                            chunkdata[x, y, z] = new Block(Block.BlockType.GOLD, pos, this, material);
                    }
                }
            }
        }
    }

    void GenerateTree(Vector3 position)
    {
        int treeHeight = 7; // Fixed tree height of 7 (3 trunk + 1 5x5 layer + 1 3x3 layer + 1 block)

        // Generate the trunk
        for (int yOffset = 0; yOffset < 3; yOffset++) // Fixed trunk height of 3
        {
            int y = (int)position.y + yOffset;
            if (y < World.chunkSize && y >= 0)
            {
                chunkdata[(int)position.x, y, (int)position.z] = new Block(Block.BlockType.WOOD, new Vector3((int)position.x, y, (int)position.z), this, material);
            }
            else
            {
                // If the tree height exceeds the chunk size, break out of the loop
                break;
            }
        }

        // Generate the leaves
        int leavesRadius = 2; // Initial radius of 2

        for (int cy = (int)position.y + 3; cy <= (int)position.y + 6; cy++)
        {
            int currentRadius;

            if (cy < (int)position.y + 5)
            {
                currentRadius = leavesRadius; // 5x5 layer
            }
            else if (cy < (int)position.y + 6)
            {
                currentRadius = leavesRadius - 1; // 3x3 layer
            }
            else
            {
                currentRadius = 0; // Single block
            }

            for (int cx = (int)position.x - currentRadius; cx <= (int)position.x + currentRadius; cx++)
            {
                for (int cz = (int)position.z - currentRadius; cz <= (int)position.z + currentRadius; cz++)
                {
                    int nx = cx;
                    int nz = cz;
                    int ny = cy;
                    if (nx >= 0 && nx < World.chunkSize && nz >= 0 && nz < World.chunkSize && ny >= 0 && ny < World.chunkSize)
                    {
                        chunkdata[nx, ny, nz] = new Block(Block.BlockType.LEAVES, new Vector3(nx, ny, nz), this, material);
                    }
                }
            }
        }
    }

    public void DrawChunk()
    {
        for (int z = 0; z < World.chunkSize; z++)
            for (int y = 0; y < World.chunkSize; y++)
                for (int x = 0; x < World.chunkSize; x++)
                    chunkdata[x, y, z].Draw();

        CombineQuads();
        MeshCollider collider = goChunk.AddComponent<MeshCollider>();
        collider.sharedMesh = goChunk.GetComponent<MeshFilter>().mesh;
        status = ChunkStatus.DONE;

    }

    void CombineQuads()
    {
        //1. Combine all children meshes
        MeshFilter[] meshFilters = goChunk.GetComponentsInChildren<MeshFilter>();
        CombineInstance[] combine = new CombineInstance[meshFilters.Length];
        int i = 0;
        while (i < meshFilters.Length)
        {
            combine[i].mesh = meshFilters[i].sharedMesh;
            combine[i].transform = meshFilters[i].transform.localToWorldMatrix;
            i++;
        }

        //2.Create a new mesg ob the parent object
        MeshFilter mf = goChunk.AddComponent<MeshFilter>();
        mf.mesh = new Mesh();

        //3. Add combined meshes on children as the parent mesh
        mf.mesh.CombineMeshes(combine);

        //4. Create renderer for the parent
        MeshRenderer renderer = goChunk.AddComponent<MeshRenderer>();
        renderer.material = material;

        //5. Delete all uncombined children
        foreach (Transform quad in goChunk.transform)
        {
            GameObject.Destroy(quad.gameObject);
        }

    }
}
