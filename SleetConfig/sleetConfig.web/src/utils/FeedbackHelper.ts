import { ElMessageBox, type messageType, ElLoading, ElMessage } from "element-plus";
import type { LoadingInstance } from "element-plus/es/components/loading/src/loading.mjs";
import { ref } from "vue";

const _messageBoxTitle = '提示';

export function ShowMessageBox(message: string, messageType: messageType, title: string) {
    ElMessageBox({
        type: messageType,
        title: title,
        message: message,
        center: true
    })
}
export function ShowSuccessMessageBox(message: string, title: string = _messageBoxTitle) {
    ElMessageBox({
        type: 'success',
        title: title,
        message: message,
        center: true
    })
}
export function ShowErrorMessageBox(message: string, title: string = _messageBoxTitle) {
    ElMessageBox({
        type: 'error',
        title: title,
        message: message,
        center: true
    })
}


export function ShowMessage(message: string, messageType: messageType, duration: number = 3, isShowClose: boolean = false) {
    ElMessage({
        message: message,
        type: messageType,
        duration: duration,
        showClose: isShowClose
    })
}
export function ShowSuccessMessage(message: string, duration: number = 3, isShowClose: boolean = false) {
    ShowMessage(message, 'success', duration, isShowClose);
}
export function ShowErrorMessage(message: string, duration: number = 3, isShowClose: boolean = false) {
    ShowMessage(message, 'error', duration, isShowClose);
}

// 以服务的方式调用的全屏 Loading 是单例的
const _loading = ref<LoadingInstance>()
export function Loading(text: string = '请稍后......'){
    _loading.value = ElLoading.service({
        fullscreen: true,
        text: text
    })
}

export function CloseLoading(){
    if(_loading.value != null){
        _loading.value.close()
    }
}