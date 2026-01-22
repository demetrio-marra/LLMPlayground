/**
 * MCP Tools Annotation File (TypeScript)
 * Generated: 2025-12-05T14:42:26.924Z
 * Server: http://localhost:60500
 * 
 * This file contains TypeScript type definitions for MCP Code Mode.
 * Use this for documentation and IDE intellisense.
 * For actual implementation, see the corresponding -impl.js file.
 */

/**
 * MCP Tool Error Response
 * Returned when a tool call fails
 */

interface MCPToolError {
    isError: true;
    error: string;
}

type MCPToolSuccess<T> = T;

type MCPToolResponse<T> = MCPToolSuccess<T> | MCPToolError;

interface MyCompanyCompanyInfoGetAllProductNamesParams {

}

interface MyPlatformProvisioningInfoParams {
    /** Order Id */
    idOrder?: string;
    /** Queue Id */
    idQueue?: number | null;
    /** Product name */
    product?: string;
}

interface MyPlatformProvisioningInfoGetByIdParams {
    /** RequestRegister Id (GUID format) */
    id: string;
}

interface MyCompanyCompanyInfoGetAllProductNamesResult {
    result: string[];
}

interface MyPlatformProvisioningInfoResult {
    result: {
        requestRegister?: {
            id?: string;
            idContract?: string | null;
            idProcessTx?: string | null;
            apiEndpointURL?: string | null;
            params?: Record<string, any> | null;
            company?: string | null;
            family?: string | null;
            product?: string | null;
            productVersion?: number | null;
            methodType?: string | null;
            methodName?: string | null;
            methodVersion?: number | null;
            methodRevision?: number | null;
            service?: string | null;
            resource?: string | null;
            status?: string | null;
            channel?: string | null;
            channelId?: string | null;
            sysAnagraphic?: string | null;
            sysCommercial?: string | null;
            sysLogin?: string | null;
            idAccount?: string | null;
            idOrder?: string | null;
            idQueueDb?: string | null;
            idQueue?: number | null;
            errorMessage?: string | null;
            requestDate?: string | null;
            operationVersion?: string | null;
            operationName?: string | null;
            claQueuesCount?: number | null;
            channelSource?: string | null;
            commercialKey?: string | null;
        };
        rtlContract?: {
            id?: string;
            name?: string;
            description?: string;
            status?: {
                actual?: string;
                error?: string;
            };
            parameters?: Record<string, any>;
            materialCode?: string;
            packageID?: string | null;
            isPackage?: boolean;
            tags?: Record<string, any>;
            isAlive?: boolean;
            commercialKey?: string;
            MyPlatformKey?: string;
            idProcessTX?: string | null;
            dateOrder?: string | null;
            domainID?: {
                resourceID?: string;
            };
            sysCommercial?: string;
            sysLogin?: string;
            sysAnag?: string;
            company?: string;
            family?: string;
            product?: string;
            productVersion?: number;
            isLastContract?: boolean;
            idAccount?: string;
            anagID?: string;
            commercialIDContract?: string;
            services?: {
                id?: string;
                name?: string;
                description?: string;
                status?: {
                    actual?: string;
                    error?: string;
                };
                parameters?: Record<string, any>;
                materialCode?: string;
                packageID?: string | null;
                isPackage?: boolean;
                tags?: Record<string, any>;
                isAlive?: boolean;
                commercialKey?: string;
                MyPlatformKey?: string;
                typeService?: string;
                resourceGroups?: {
                    id?: string;
                    name?: string;
                    description?: string;
                    status?: {
                        actual?: string;
                        error?: string;
                    };
                    parameters?: Record<string, any>;
                    materialCode?: string;
                    packageID?: string | null;
                    isPackage?: boolean;
                    tags?: Record<string, any>;
                    isAlive?: boolean;
                    commercialKey?: string;
                    MyPlatformKey?: string;
                    ranges?: {
                        rangeType?: string;
                        range?: {
                            dateStart?: string;
                            dateEnd?: string;
                            duration?: {
                                day?: number;
                                month?: number;
                                year?: number;
                            };
                        };
                    }[];
                    rangeDatesType?: number;
                    typeResource?: string;
                    revokeSystem?: string;
                    resources?: {
                        id?: string;
                        name?: string;
                        description?: string;
                        status?: {
                            actual?: string;
                            error?: string;
                        };
                        parameters?: Record<string, any>;
                        materialCode?: string;
                        packageID?: string | null;
                        isPackage?: boolean;
                        tags?: Record<string, any>;
                        isAlive?: boolean;
                        commercialKey?: string;
                        MyPlatformKey?: string;
                        ranges?: Record<string, any>[];
                        typeResource?: string;
                        revokeSystem?: string;
                        serviceKey?: string;
                        sysSupply?: string;
                        sysServiceAnag?: string;
                        commercialIDOrder?: string;
                        commercialIDPos?: string;
                        commercialIDArticle?: string;
                        commercialOrderDate?: string;
                        commercialIDResource?: string;
                        serviceIDAnagraphic?: string;
                    }[];
                    min?: number;
                    max?: number;
                    value?: number;
                    serviceKey?: string;
                    sysSupply?: string;
                    sysServiceAnag?: string;
                    commercialIDOrder?: string;
                    commercialIDPos?: string;
                    commercialIDArticle?: string;
                    commercialOrderDate?: string;
                    commercialIDResource?: string;
                    serviceIDAnagraphic?: string;
                }[];
            }[];
        };
        queue?: {
            id?: number;
            firstQueueId?: number;
            prevQueueId?: number | null;
            nextQueueId?: number | null;
            lastQueueId?: number;
            progressivoAccodamento?: number;
            stato?: string;
            operationName?: string | null;
            dataQueued?: string;
            dataCreating?: string;
            numExecution?: number;
            dataStart?: string | null;
            dataEnd?: string | null;
            message?: string | null;
            idProcessTx?: string | null;
        };
    }[];
}

interface MyPlatformProvisioningInfoGetByIdResult {
    requestRegister?: {
        id?: string;
        idContract?: string | null;
        idProcessTx?: string | null;
        apiEndpointURL?: string | null;
        params?: Record<string, any> | null;
        company?: string | null;
        family?: string | null;
        product?: string | null;
        productVersion?: number | null;
        methodType?: string | null;
        methodName?: string | null;
        methodVersion?: number | null;
        methodRevision?: number | null;
        service?: string | null;
        resource?: string | null;
        status?: string | null;
        channel?: string | null;
        channelId?: string | null;
        sysAnagraphic?: string | null;
        sysCommercial?: string | null;
        sysLogin?: string | null;
        idAccount?: string | null;
        idOrder?: string | null;
        idQueueDb?: string | null;
        idQueue?: number | null;
        errorMessage?: string | null;
        requestDate?: string | null;
        operationVersion?: string | null;
        operationName?: string | null;
        claQueuesCount?: number | null;
        channelSource?: string | null;
        commercialKey?: string | null;
    };
    rtlContract?: {
        id?: string;
        name?: string;
        description?: string;
        status?: {
            actual?: string;
            error?: string;
        };
        parameters?: Record<string, any>;
        materialCode?: string;
        packageID?: string | null;
        isPackage?: boolean;
        tags?: Record<string, any>;
        isAlive?: boolean;
        commercialKey?: string;
        MyPlatformKey?: string;
        idProcessTX?: string | null;
        dateOrder?: string | null;
        domainID?: {
            resourceID?: string;
        };
        sysCommercial?: string;
        sysLogin?: string;
        sysAnag?: string;
        company?: string;
        family?: string;
        product?: string;
        productVersion?: number;
        isLastContract?: boolean;
        idAccount?: string;
        anagID?: string;
        commercialIDContract?: string;
        services?: {
            id?: string;
            name?: string;
            description?: string;
            status?: {
                actual?: string;
                error?: string;
            };
            parameters?: Record<string, any>;
            materialCode?: string;
            packageID?: string | null;
            isPackage?: boolean;
            tags?: Record<string, any>;
            isAlive?: boolean;
            commercialKey?: string;
            MyPlatformKey?: string;
            typeService?: string;
            resourceGroups?: {
                id?: string;
                name?: string;
                description?: string;
                status?: {
                    actual?: string;
                    error?: string;
                };
                parameters?: Record<string, any>;
                materialCode?: string;
                packageID?: string | null;
                isPackage?: boolean;
                tags?: Record<string, any>;
                isAlive?: boolean;
                commercialKey?: string;
                MyPlatformKey?: string;
                ranges?: {
                    rangeType?: string;
                    range?: {
                        dateStart?: string;
                        dateEnd?: string;
                        duration?: {
                            day?: number;
                            month?: number;
                            year?: number;
                        };
                    };
                }[];
                rangeDatesType?: number;
                typeResource?: string;
                revokeSystem?: string;
                resources?: {
                    id?: string;
                    name?: string;
                    description?: string;
                    status?: {
                        actual?: string;
                        error?: string;
                    };
                    parameters?: Record<string, any>;
                    materialCode?: string;
                    packageID?: string | null;
                    isPackage?: boolean;
                    tags?: Record<string, any>;
                    isAlive?: boolean;
                    commercialKey?: string;
                    MyPlatformKey?: string;
                    ranges?: Record<string, any>[];
                    typeResource?: string;
                    revokeSystem?: string;
                    serviceKey?: string;
                    sysSupply?: string;
                    sysServiceAnag?: string;
                    commercialIDOrder?: string;
                    commercialIDPos?: string;
                    commercialIDArticle?: string;
                    commercialOrderDate?: string;
                    commercialIDResource?: string;
                    serviceIDAnagraphic?: string;
                }[];
                min?: number;
                max?: number;
                value?: number;
                serviceKey?: string;
                sysSupply?: string;
                sysServiceAnag?: string;
                commercialIDOrder?: string;
                commercialIDPos?: string;
                commercialIDArticle?: string;
                commercialOrderDate?: string;
                commercialIDResource?: string;
                serviceIDAnagraphic?: string;
            }[];
        }[];
    };
    queue?: {
        id?: number;
        firstQueueId?: number;
        prevQueueId?: number | null;
        nextQueueId?: number | null;
        lastQueueId?: number;
        progressivoAccodamento?: number;
        stato?: string;
        operationName?: string | null;
        dataQueued?: string;
        dataCreating?: string;
        numExecution?: number;
        dataStart?: string | null;
        dataEnd?: string | null;
        message?: string | null;
        idProcessTx?: string | null;
    };
}

/**
 * @tool MyCompany_CompanyInfo_GetAllProductNames
 * @description CompanyInfo - Retrieves all available product names.
 * @inputSchema MyCompanyCompanyInfoGetAllProductNamesParams
 * @outputSchema MCPToolResponse<MyCompanyCompanyInfoGetAllProductNamesResult>
 * @errorSchema MCPToolError
 */
declare function MyCompany_CompanyInfo_GetAllProductNames(params: MyCompanyCompanyInfoGetAllProductNamesParams): Promise<MCPToolResponse<MyCompanyCompanyInfoGetAllProductNamesResult>>;

/**
 * @tool MyPlatform_ProvisioningInfo
 * @description Get provisioning information. Returns a list of provisioning information matching the search criteria. If only one result is found, it includes detailed rtlContract and Queue information.
 * @inputSchema MyPlatformProvisioningInfoParams
 * @outputSchema MCPToolResponse<MyPlatformProvisioningInfoResult>
 * @errorSchema MCPToolError
 */
declare function MyPlatform_ProvisioningInfo(params: MyPlatformProvisioningInfoParams): Promise<MCPToolResponse<MyPlatformProvisioningInfoResult>>;

/**
 * @tool MyPlatform_ProvisioningInfo_GetById
 * @description Get provisioning information by RequestRegister ID. Returns detailed provisioning information including RequestRegister, rtlContract, and Queue data.
 * @inputSchema MyPlatformProvisioningInfoGetByIdParams
 * @outputSchema MCPToolResponse<MyPlatformProvisioningInfoGetByIdResult>
 * @errorSchema MCPToolError
 */
declare function MyPlatform_ProvisioningInfo_GetById(params: MyPlatformProvisioningInfoGetByIdParams): Promise<MCPToolResponse<MyPlatformProvisioningInfoGetByIdResult>>;

// Export all tool function declarations
export {
    MyCompany_CompanyInfo_GetAllProductNames,
    MyPlatform_ProvisioningInfo,
    MyPlatform_ProvisioningInfo_GetById
};
