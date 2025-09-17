<script setup lang="ts">
    import { ref } from 'vue';
    import * as Api from '@/utils/ApiRequest'
    import * as DataModels from '@/models/Data'

    const _emits = defineEmits<{
        SelectAppEvent:[DataModels.App]
    }>()

    const _isVisible = ref(false)
    const _appList = ref<DataModels.App[]>()

    const RefereshData = async () => {
        const rr = await Api.GetApps({
        })
        if(rr.IsSuccess)
        {
            _appList.value = rr.Result
        }
    }

    const HandleSelectApp = (app: DataModels.App) => {
        _emits('SelectAppEvent', app)
        _isVisible.value = false
    }

    function OpenToSelectApp(){
        _isVisible.value = true;
        RefereshData()
    }

    defineExpose({
        OpenToSelectApp
    })
</script>

<template>
    <el-dialog title="title" width="600px" v-model="_isVisible">
        <el-table :data="_appList" highlight-current-row @row-dblclick="HandleSelectApp" border>
                <el-table-column label="AppId" prop="AppId" width="100"></el-table-column>
                <el-table-column label="应用名称" prop="AppName"></el-table-column>
        </el-table>
    </el-dialog>
</template>

<style lang="css" scoped>
</style>