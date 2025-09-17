export interface RrInterface<T> {
  Code: number
  IsSuccess: boolean
  Error: string
  Result: T
}

export interface RrBaseInterface{
  Code: number
  IsSuccess: boolean
  Error: string
}