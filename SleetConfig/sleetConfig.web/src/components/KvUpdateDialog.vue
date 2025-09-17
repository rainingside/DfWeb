<script setup lang="ts">
    import { ref } from 'vue';
    import type * as DataModels from '@/models/Data'
    import * as Api from '@/utils/ApiRequest' 

    const _emits = defineEmits<{
        SaveKvEvent: [boolean, DataModels.AppKv]
    }>()
    function TriggerSaveKvEvent(isNew: boolean, kv: DataModels.AppKv){
        _emits('SaveKvEvent', isNew, kv)
    }

    const _isVisible = ref(false)
    const _title = ref('')
    const _nsId = ref(0)
    const _isVisibleKvId = ref(false)
    const _kvId = ref<number | null>(null)
    const _key = ref('')
    const _value = ref('')
    const _remarks = ref<string | null>(null)

    function OpenAndInitData(nsId: number, kvInfo: DataModels.AppKv | null){
        _isVisible.value = true
        _nsId.value = nsId
        if(kvInfo == null){
            _title.value = '新增配置'
            _isVisibleKvId.value = false
            _kvId.value = null
            _key.value = ''
            _value.value = ''
            _remarks.value = null
        }
        else{
            _title.value = '修改配置'
            _isVisibleKvId.value = true
            _kvId.value = kvInfo.KvId
            _key.value = kvInfo.Key
            _value.value = kvInfo.Value
            _remarks.value = kvInfo.Remarks
        }
    }

    const SaveKv = async () => {
        if(_kvId.value == null){
            const rr = await Api.NewKv({
                NsId: _nsId.value,
                Key: _key.value,
                Value: _value.value,
                Remarks: _remarks.value
            })
            if(rr.IsSuccess){
                TriggerSaveKvEvent(true, rr.Result)
                Close()
            }
        }
        else{
            const rr = await Api.AlterKv({
                NsId: _nsId.value,
                KvId: _kvId.value,
                Key: _key.value,
                Value: _value.value,
                Remarks: _remarks.value
            })
            if(rr.IsSuccess){
                TriggerSaveKvEvent(false, rr.Result)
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
            <el-form-item label="KvID" v-show="_isVisibleKvId">
                <el-input v-model="_kvId" disabled></el-input>
            </el-form-item>
            <el-form-item label="Key">
                <el-input v-model="_key"></el-input>
            </el-form-item>
            <el-form-item label="Value">
                <el-input v-model="_value"></el-input>
            </el-form-item>
            <el-form-item label="备注">
                <el-input v-model="_remarks"></el-input>
            </el-form-item>
            <el-form-item>
                <el-button @click="SaveKv">保存</el-button>
                <el-button @click="Close">关闭</el-button>
            </el-form-item>
        </el-form>
    </el-dialog>
</template>

<style lang="css" scoped>
</style>