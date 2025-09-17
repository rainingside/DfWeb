/// <reference types="vite/client" />
interface ImportMetaEnv {
  readonly VITE_ApiURL: string
  readonly VITE_SignatureKey: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}