<script setup lang="ts">
    import { ref } from 'vue';
    import * as DataModels from '@/models/Data'
    import * as Api from '@/utils/ApiRequest';

    const _emits = defineEmits<{
        SaveApp: [boolean, DataModels.App]
    }>()

    const _isVisible = ref(false)
    const _appInfo = ref<DataModels.App | null>(null)
    const _title = ref('')
    const _appId = ref(0)
    const _appName = ref('')
    const _isVisibleAppId = ref(false);

    function OpenAndInitData(isVisible: boolean, appinfo: DataModels.App | null) {
        _isVisible.value = isVisible
        _appInfo.value = appinfo
        if(_appInfo.value != null){
            _title.value = '编辑应用信息'
            _appId.value = _appInfo.value.AppId
            _appName.value = _appInfo.value.AppName
            _isVisibleAppId.value = true
        }
        else{
            _title.value = '新增应用'
            _appId.value = 0;
            _appName.value = '';
            _isVisibleAppId.value = false
        }
    }

    const SaveApp = async () =>{
        if(_appInfo.value == null){//新增
            const rr = await Api.NewApp({
                AppName: _appName.value
            });
            if(rr.IsSuccess){
                _emits('SaveApp', true, rr.Result)
                Close()
            }
        }
        else{//修改
            const rr = await Api.AlterApp({
                AppId: _appId.value,
                AppName: _appName.value
            });
            if(rr.IsSuccess){
                _emits('SaveApp', false, rr.Result)
                Close()
            }
        }
    }

    const Close = () => {
        _isVisible.value = false
    }

    defineExpose({
        OpenAndInitData
    })
</script>

<template>
    <el-dialog v-model="_isVisible" :title="_title" width="800px" height="600px"  @close="Close" align-center>
        <el-form label-width="200px" label-position="left" size="large">
            <el-form-item label="应用ID" v-show="_isVisibleAppId">
                <el-input v-model="_appId" disabled></el-input>
            </el-form-item>
            <el-form-item label="应用名称">
                <el-input v-model="_appName"></el-input>
            </el-form-item>
            <el-form-item>
                <el-button @click="SaveApp">保存</el-button>
                <el-button @click="Close">关闭</el-button>
            </el-form-item>
        </el-form>
    </el-dialog>
</template>

<style lang="css" scoped>
</style>