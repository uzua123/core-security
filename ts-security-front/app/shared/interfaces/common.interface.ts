export interface ResponseApi<T> {
    code: number;       
    isSuccess: boolean;
    message: string;
    data: T;
    errors: Array<string>;
}

export class PaginatedList<T> {
    items: T[]=[]; 
    pageNumber: number=0;
    totalPages: number=0;
    totalCount: number=0;
    hasPreviousPage: boolean=false;
    hasNextPage: boolean=false;
}

export class PaginatedResponse<T> {
    items: T[]=[]; 
    pageNumber: number=0;
    totalPages: number=0;
    totalCount: number=0;
    hasPreviousPage: boolean=false;
    hasNextPage: boolean=false;
}

export interface SelectOption {
    id: number;
    descripcion: string;
}
