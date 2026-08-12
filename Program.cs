//*****************************************************************************
//** 2958. Length of Longest Subarray With at Most K Frequency      leetcode **
//*****************************************************************************

typedef struct
{
    int key;
    int count;
    int used;
} HashEntry;

static unsigned int getHash(int key)
{
    unsigned int x = (unsigned int)key;

    x ^= x >> 16;
    x *= 0x7feb352d;
    x ^= x >> 15;
    x *= 0x846ca68b;
    x ^= x >> 16;

    return x;
}

static HashEntry *getEntry(HashEntry *table, int tableSize, int key)
{
    unsigned int index = getHash(key) & (tableSize - 1);

    while (table[index].used)
    {
        if (table[index].key == key)
            return &table[index];

        index = (index + 1) & (tableSize - 1);
    }

    table[index].used = 1;
    table[index].key = key;
    table[index].count = 0;

    return &table[index];
}

int maxSubarrayLength(int* nums, int numsSize, int k)
{
    int tableSize = 1;

    while (tableSize < numsSize * 2)
        tableSize <<= 1;

    HashEntry *table = calloc(tableSize, sizeof(HashEntry));

    int left = 0;
    int retVal = 0;

    for (int right = 0; right < numsSize; right++)
    {
        HashEntry *rightEntry = getEntry(table, tableSize, nums[right]);
        rightEntry->count++;

        while (rightEntry->count > k)
        {
            HashEntry *leftEntry = getEntry(table, tableSize, nums[left]);
            leftEntry->count--;

            left++;
        }

        int currentLength = right - left + 1;

        if (currentLength > retVal)
            retVal = currentLength;
    }

    free(table);

    return retVal;
}